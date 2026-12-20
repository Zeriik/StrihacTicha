using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace StrihacTicha
{
    // Spúšťanie programu FFmpeg - čítanie zvuku a export videa
    public static class FFmpeg
    {
        private const int VzorkovaFrekvencia = 8000;

        // Hľadá ffmpeg.exe vedľa aplikácie, potom v systéme. Ak ho nenájde, vráti null.
        public static string NajdiFFmpeg()
        {
            string vedlaAplikacie = Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe");
            if (File.Exists(vedlaAplikacie))
                return vedlaAplikacie;

            try
            {
                using (Process proces = Process.Start(VytvorNastavenie("ffmpeg", "-version")))
                {
                    proces.StandardOutput.ReadToEnd();
                    proces.StandardError.ReadToEnd();
                    proces.WaitForExit();
                }
                return "ffmpeg";
            }
            catch (Win32Exception)
            {
                return null;
            }
        }

        // Načíta zvuk ako 16-bitové čísla (mono, 8000 Hz) a vráti hlasitosť každých 10 ms.
        // Pri chybe vráti null a dôvod v parametri chyba.
        public static float[] NacitajHlasitost(string ffmpeg, string video, out string chyba)
        {
            chyba = null;

            // -vn = bez obrazu, -ac 1 = mono, -f s16le - = surové čísla priamo do aplikácie
            string argumenty = $"-v error -i \"{video}\" -vn -ac 1 -ar {VzorkovaFrekvencia} -f s16le -";

            List<float> hlasitost = new List<float>();
            int vzoriekVOkne = (int)(VzorkovaFrekvencia * DetektorTicha.DlzkaOkna);  // 80 vzoriek = 10 ms
            byte[] buffer = new byte[vzoriekVOkne * 2];                               // každá vzorka má 2 bajty

            try
            {
                using (Process proces = Process.Start(VytvorNastavenie(ffmpeg, argumenty)))
                {
                    // chyby čítame súčasne, inak by sa FFmpeg mohol zaseknúť
                    Task<string> chyby = proces.StandardError.ReadToEndAsync();
                    Stream vystup = proces.StandardOutput.BaseStream;

                    while (PrecitajCeleOkno(vystup, buffer))
                    {
                        // hlasitosť kúsku = najväčšia vzorka
                        int maximum = 0;
                        for (int i = 0; i < vzoriekVOkne; i++)
                        {
                            short vzorka = BitConverter.ToInt16(buffer, i * 2);
                            int absolutna = Math.Abs((int)vzorka);
                            if (absolutna > maximum)
                                maximum = absolutna;
                        }

                        // vydelením 32768 dostaneme hodnotu 0 až 1
                        hlasitost.Add(maximum / 32768f);
                    }

                    proces.WaitForExit();

                    if (proces.ExitCode != 0)
                    {
                        chyba = PrelozChybu(chyby.Result);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                chyba = "FFmpeg sa nepodarilo spustiť.\n\nPodrobnosti: " + ex.Message;
                return null;
            }

            if (hlasitost.Count == 0)
            {
                chyba = "Video nemá zvukovú stopu, takže v ňom nie je čo hľadať. Vyber video so zvukom.";
                return null;
            }

            return hlasitost.ToArray();
        }

        // Každý ponechaný úsek vystrihne do dočasného súboru a potom ich spojí do jedného MP4.
        // Vráti null, ak je všetko v poriadku, inak text chyby.
        public static string Exportuj(string ffmpeg, string vstup, string vystup, List<Usek> ponechat,
                                    string preset, int crf, bool vyrovnatHlasitost, Action<int> hlasPriebeh)
        {
            string docasnyPriecinok = Path.Combine(Path.GetTempPath(), "StrihacTicha_" + Guid.NewGuid().ToString("N"));

            try
            {
                Directory.CreateDirectory(docasnyPriecinok);

                // 1. vystrihnutie kúskov
                List<string> zoznamKuskov = new List<string>();

                for (int i = 0; i < ponechat.Count; i++)
                {
                    Usek u = ponechat[i];
                    string kusok = Path.Combine(docasnyPriecinok, $"kusok_{i:0000}.mkv");

                    // InvariantCulture = desatinná bodka namiesto čiarky
                    string zaciatok = u.Zaciatok.ToString("0.000", CultureInfo.InvariantCulture);
                    string dlzka = u.Dlzka.ToString("0.000", CultureInfo.InvariantCulture);

                    // -ss = začiatok, -t = dĺžka, zvuk zatiaľ nekomprimovaný (pcm), aby pri spájaní nevznikli medzery
                    string argumenty = $"-y -v error -ss {zaciatok} -i \"{vstup}\" -t {dlzka} " +
                                       $"-c:v libx264 -preset {preset} -crf {crf} -pix_fmt yuv420p " +
                                       $"-c:a pcm_s16le \"{kusok}\"";

                    string chyba = SpustiFFmpeg(ffmpeg, argumenty);
                    if (chyba != null)
                        return chyba;   // finally aj tak upracne dočasné súbory

                    // FFmpeg chce v zozname lomky /
                    zoznamKuskov.Add($"file '{kusok.Replace('\\', '/')}'");

                    hlasPriebeh((i + 1) * 95 / ponechat.Count);
                }

                // 2. spojenie kúskov (concat) - obraz sa len skopíruje, zvuk sa zakóduje do AAC
                string zoznamSubor = Path.Combine(docasnyPriecinok, "zoznam.txt");
                File.WriteAllLines(zoznamSubor, zoznamKuskov);

                string zvukovyFilter = "";
                // vyrovnanie hlasitosti na -14 LUFS (štandard YouTube)
                if (vyrovnatHlasitost)
                {
                    zvukovyFilter = "-af loudnorm=I=-14:TP=-1.5:LRA=11 -ar 48000 ";
                }

                string spojenie = $"-y -v error -f concat -safe 0 -i \"{zoznamSubor}\" " +
                                  $"-c:v copy {zvukovyFilter}-c:a aac -b:a 192k -movflags +faststart \"{vystup}\"";
                string chybaSpojenia = SpustiFFmpeg(ffmpeg, spojenie);
                if (chybaSpojenia != null)
                    return chybaSpojenia;

                hlasPriebeh(100);
                return null;   // všetko v poriadku
            }
            catch (Exception ex)
            {
                return "Pri exporte nastala chyba.\n\nPodrobnosti: " + ex.Message;
            }
            finally
            {
                try
                {
                    // dočasné súbory sa zmažú vždy, aj pri chybe
                    Directory.Delete(docasnyPriecinok, true);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        // Spustí FFmpeg a počká na koniec. Vráti null alebo text chyby.
        private static string SpustiFFmpeg(string ffmpeg, string argumenty)
        {
            using (Process proces = Process.Start(VytvorNastavenie(ffmpeg, argumenty)))
            {
                proces.StandardOutput.ReadToEndAsync();
                string chyby = proces.StandardError.ReadToEnd();
                proces.WaitForExit();

                if (proces.ExitCode != 0)
                    return PrelozChybu(chyby);
            }
            return null;
        }

        // Preklad najčastejších chýb FFmpeg do slovenčiny
        private static string PrelozChybu(string text)
        {
            if (text.Contains("does not contain any stream") || text.Contains("matches no streams"))
                return "Video nemá zvukovú stopu, takže v ňom nie je čo hľadať. Vyber video so zvukom.";

            if (text.Contains("Invalid data found") || text.Contains("moov atom not found"))
                return "Súbor je poškodený alebo to nie je video.";

            if (text.Contains("No such file"))
                return "Súbor sa nenašiel. Možno bol medzitým presunutý alebo vymazaný.";

            if (text.Contains("Permission denied"))
                return "K súboru nie je prístup. Možno je otvorený v inom programe, zavri ho a skús znova.";

            if (text.Contains("No space left"))
                return "Na disku nie je dosť miesta.";

            return "FFmpeg nevedel video spracovať.\n\nPodrobnosti:\n" + text.Trim();
        }

        // Prečíta presne toľko bajtov, koľko má buffer. Na konci dát vráti false.
        private static bool PrecitajCeleOkno(Stream stream, byte[] buffer)
        {
            int precitane = 0;
            while (precitane < buffer.Length)
            {
                int pocet = stream.Read(buffer, precitane, buffer.Length - precitane);
                if (pocet == 0)
                    return false;
                precitane += pocet;
            }
            return true;
        }

        // Spustenie FFmpeg bez okna, s čítaním jeho výstupu
        private static ProcessStartInfo VytvorNastavenie(string program, string argumenty)
        {
            ProcessStartInfo nastavenie = new ProcessStartInfo(program, argumenty);
            nastavenie.UseShellExecute = false;         // spusti program priamo
            nastavenie.CreateNoWindow = true;           // bez čierneho okna konzoly
            nastavenie.RedirectStandardOutput = true;   // výstup čítame my
            nastavenie.RedirectStandardError = true;    // chyby tiež
            return nastavenie;
        }
    }
}
