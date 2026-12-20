using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace StrihacTicha
{
    // Hlavné okno - ovládanie, kontrola vstupov a kreslenie zvukovej vlny
    public partial class HlavneOkno : Form
    {
        private static readonly string[] PovoleneFormaty = { ".mp4", ".mov", ".mkv", ".avi", ".webm", ".m4v" };

        private string ffmpegCesta;                        // kde je ffmpeg.exe (null = nenašiel sa)
        private string cestaVidea;                         // práve otvorené video
        private float[] hlasitost;                         // hlasitosť po 10 ms kúskoch (null = video nie je načítané)
        private List<Usek> ticheUseky = new List<Usek>();  // nájdené tiché miesta

        // údaje pre export
        private string cestaExportu;
        private List<Usek> usekyNaExport;
        private double dlzkaPoStrihu;
        private bool vyrovnatHlasitost;

        // text chyby z načítania (null = bez chyby)
        private string chybaNacitania;

        public HlavneOkno()
        {
            InitializeComponent();

            cmbKvalita.SelectedIndex = 1;   // predvolene "Štandardný"
            AktualizujPopisPrahu();
            ZapniOvladanie(true);
            AktualizujSuhrn();
        }

        // dĺžka videa v sekundách
        private double DlzkaVidea
        {
            get { return hlasitost == null ? 0 : hlasitost.Length * DetektorTicha.DlzkaOkna; }
        }

        // beží práve načítanie alebo export?
        private bool Pracuje
        {
            get { return bwNacitanie.IsBusy || bwExport.IsBusy; }
        }

        // ---- Spustenie a zatvorenie okna ----

        // Po zobrazení okna skontroluje, či je dostupný FFmpeg
        private void HlavneOkno_Shown(object sender, EventArgs e)
        {
            ffmpegCesta = FFmpeg.NajdiFFmpeg();

            if (ffmpegCesta == null)
            {
                lblStav.Text = "FFmpeg sa nenašiel - aplikácia nemôže pracovať s videom.";
                MessageBox.Show(
                    "Nenašiel sa program FFmpeg, ktorý aplikácia potrebuje na prácu s videom.\n\n" +
                    "Stiahni ffmpeg.exe (napr. z https://www.gyan.dev/ffmpeg/builds/) " +
                    "a skopíruj ho do priečinka, kde je táto aplikácia. Potom ju spusti znova.",
                    "Chýba FFmpeg", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                lblStav.Text = "Pripravené. Otvor video alebo ho pretiahni do okna.";
            }
        }

        // Počas práce nedovolí zavrieť okno
        private void HlavneOkno_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Pracuje)
            {
                MessageBox.Show("Počkaj, kým sa práca dokončí.", "Aplikácia pracuje",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
            }
        }

        // ---- Otvorenie a načítanie videa ----

        private void btnOtvorit_Click(object sender, EventArgs e)
        {
            OtvoritVideo();
        }

        private void menuOtvorit_Click(object sender, EventArgs e)
        {
            OtvoritVideo();
        }

        private void OtvoritVideo()
        {
            if (!JeFFmpegDostupny())
                return;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                NacitajVideo(openFileDialog.FileName);
        }

        // Pretiahnutie súboru do okna
        private void HlavneOkno_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop) && !Pracuje)
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void HlavneOkno_DragDrop(object sender, DragEventArgs e)
        {
            string[] subory = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (subory.Length > 0 && JeFFmpegDostupny())
                NacitajVideo(subory[0]);
        }

        private bool JeFFmpegDostupny()
        {
            if (ffmpegCesta != null)
                return true;

            MessageBox.Show("Bez FFmpeg nie je možné pracovať s videom.\nSkopíruj ffmpeg.exe vedľa aplikácie a spusti ju znova.",
                "Chýba FFmpeg", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // Skontroluje príponu a spustí načítanie zvuku na pozadí
        private void NacitajVideo(string cesta)
        {
            if (Pracuje)
                return;

            string pripona = Path.GetExtension(cesta).ToLower();
            if (!PovoleneFormaty.Contains(pripona))
            {
                MessageBox.Show(
                    $"Súbor \"{Path.GetFileName(cesta)}\" nie je podporované video.\n\n" +
                    $"Podporované formáty: {string.Join(", ", PovoleneFormaty)}",
                    "Nesprávny súbor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cestaVidea = cesta;
            hlasitost = null;
            ticheUseky.Clear();
            dgvUseky.Rows.Clear();
            errorProvider.Clear();
            lblAnalyza.Text = "";
            AktualizujSuhrn();
            pbVlna.Invalidate();

            lblSubor.Text = "Načítavam: " + Path.GetFileName(cesta) + " ...";
            lblStav.Text = "Čítam zvuk z videa, chvíľu to môže trvať...";
            progressBar.Style = ProgressBarStyle.Marquee;   // "behajúci" pruh - nevieme, ako dlho to potrvá
            ZapniOvladanie(false);

            bwNacitanie.RunWorkerAsync(cesta);
        }

        // Beží na pozadí - tu sa nesmú meniť komponenty okna
        private void bwNacitanie_DoWork(object sender, DoWorkEventArgs e)
        {
            string cesta = (string)e.Argument;

            e.Result = FFmpeg.NacitajHlasitost(ffmpegCesta, cesta, out chybaNacitania);
        }

        // Načítanie skončilo - spracovanie výsledku alebo chyby
        private void bwNacitanie_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Value = 0;

            float[] vysledok = e.Result as float[];
            if (e.Error != null || vysledok == null)
            {
                string dovod = e.Error != null ? e.Error.Message : chybaNacitania;
                ZrusVideo("Video sa nepodarilo načítať.");
                MessageBox.Show(dovod, "Video sa nedá spracovať", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // video musí mať aspoň 1 sekundu zvuku
            if (vysledok.Length < 100)
            {
                ZrusVideo("Video je príliš krátke alebo nemá zvuk.");
                MessageBox.Show("Video je príliš krátke alebo nemá zvukovú stopu.", "Nedá sa spracovať",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            hlasitost = vysledok;
            lblSubor.Text = Path.GetFileName(cestaVidea) + "   (" + FormatCas(DlzkaVidea) + ")";
            ZapniOvladanie(true);

            // prah sa po načítaní nastaví automaticky
            NastavPrahAutomaticky(false);
            Prepocitaj();
        }

        // Návrat do stavu bez videa
        private void ZrusVideo(string sprava)
        {
            cestaVidea = null;
            hlasitost = null;
            lblSubor.Text = "Žiadne video - otvor súbor alebo ho pretiahni do okna";
            lblStav.Text = sprava;
            ZapniOvladanie(true);
            AktualizujSuhrn();
            pbVlna.Invalidate();
        }

        // ---- Nastavenia a hľadanie ticha ----

        private void tbPrah_ValueChanged(object sender, EventArgs e)
        {
            AktualizujPopisPrahu();
            Prepocitaj();
        }

        private void nastavenie_ValueChanged(object sender, EventArgs e)
        {
            Prepocitaj();
        }

        private void btnAuto_Click(object sender, EventArgs e)
        {
            NastavPrahAutomaticky(true);
        }

        // Nastaví posuvník prahu podľa analýzy zvuku
        private void NastavPrahAutomaticky(bool zobrazitUpozornenie)
        {
            if (hlasitost == null)
                return;

            AnalyzaZvuku analyza = DetektorTicha.AnalyzujZvuk(hlasitost);
            lblAnalyza.Text = $"Šum pozadia: {analyza.SumDb:0} dB\nReč: {analyza.RecDb:0} dB";

            // reč sa od šumu takmer nelíši - automatika nevie určiť ticho
            if (!analyza.JeRozdielDostatocny)
            {
                lblAnalyza.Text += "  (príliš malý rozdiel)";
                lblStav.Text = "Video nemá zreteľné pauzy - nastav prah ručne.";
                if (zobrazitUpozornenie)
                {
                    MessageBox.Show(
                        "Reč je len o málo hlasnejšia ako šum v pozadí (napr. hudba alebo hluk po celý čas).\n" +
                        "Automatika nevie spoľahlivo určiť ticho, nastav prah posuvníkom ručne.",
                        "Automatické nastavenie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            int prah = (int)Math.Round(analyza.PrahDb);
            prah = Math.Max(tbPrah.Minimum, Math.Min(tbPrah.Maximum, prah));

            tbPrah.Value = prah;   // toto spustí tbPrah_ValueChanged => Prepocitaj()
            lblStav.Text = $"Prah ticha bol nastavený automaticky na {prah} dB. Skontroluj červené miesta.";
        }

        private void AktualizujPopisPrahu()
        {
            lblPrah.Text = $"Prah ticha: {tbPrah.Value} dB  (všetko tichšie sa berie ako ticho)";
        }

        // Znova nájde ticho podľa nastavení a všetko prekreslí
        private void Prepocitaj()
        {
            if (hlasitost == null)
                return;

            errorProvider.Clear();
            double minTicho = (double)nudMinTicho.Value;
            double rezerva = (double)nudRezerva.Value;

            // rezerva sa odpočíta z oboch strán ticha, nesmie byť väčšia ako polovica
            if (rezerva * 2 >= minTicho)
            {
                errorProvider.SetError(nudRezerva, "Rezerva musí byť menšia ako polovica minimálnej dĺžky ticha.");
                ticheUseky.Clear();
            }
            else
            {
                ticheUseky = DetektorTicha.NajdiTicho(hlasitost, tbPrah.Value, minTicho, rezerva);

                if (ticheUseky.Count == 0)
                    errorProvider.SetError(tbPrah, "Nenašlo sa žiadne ticho. Skús posunúť prah doprava alebo zmenšiť minimálnu dĺžku.");
            }

            NaplnTabulku();
            AktualizujSuhrn();
            pbVlna.Invalidate();   // Invalidate = "prekresli sa" (zavolá sa pbVlna_Paint)
        }

        // ---- Tabuľka s tichými miestami ----

        private void NaplnTabulku()
        {
            dgvUseky.Rows.Clear();

            foreach (Usek u in ticheUseky)
            {
                int index = dgvUseky.Rows.Add(u.Vystrihnut, FormatCas(u.Zaciatok), FormatCas(u.Koniec), u.Dlzka.ToString("0.00") + " s");

                // k riadku si uložíme úsek, aby sme ho vedeli neskôr nájsť
                dgvUseky.Rows[index].Tag = u;
            }

            dgvUseky.ClearSelection();
        }

        // Potvrdí checkbox hneď po kliknutí, nie až po opustení bunky
        private void dgvUseky_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvUseky.IsCurrentCellDirty)
                dgvUseky.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // Zaškrtnutie / odškrtnutie strihu v tabuľke
        private void dgvUseky_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colVystrihnut.Index)
                return;

            DataGridViewRow riadok = dgvUseky.Rows[e.RowIndex];
            Usek u = riadok.Tag as Usek;
            if (u == null)
                return;

            u.Vystrihnut = (bool)riadok.Cells[colVystrihnut.Index].Value;
            AktualizujSuhrn();
            pbVlna.Invalidate();
        }

        private void dgvUseky_SelectionChanged(object sender, EventArgs e)
        {
            pbVlna.Invalidate();
        }

        // ---- Zvuková vlna (PictureBox) ----

        // Kreslenie: tiché úseky, zvuková vlna a čiara prahu
        private void pbVlna_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int sirka = pbVlna.ClientSize.Width;
            int vyska = pbVlna.ClientSize.Height;
            int stred = vyska / 2;

            if (hlasitost == null)
            {
                TextRenderer.DrawText(g, "Tu sa zobrazí zvuková vlna videa", Font, pbVlna.ClientRectangle,
                    Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            // 1. tiché úseky (červená = vystrihnúť, sivá = nechať, žltá = vybraný)
            Usek vybrany = VybranyUsek();
            using (SolidBrush cervena = new SolidBrush(Color.FromArgb(110, 230, 60, 60)))
            using (SolidBrush siva = new SolidBrush(Color.FromArgb(60, 170, 170, 170)))
            using (SolidBrush zlta = new SolidBrush(Color.FromArgb(150, 255, 200, 0)))
            {
                foreach (Usek u in ticheUseky)
                {
                    int x1 = CasNaX(u.Zaciatok);
                    int x2 = CasNaX(u.Koniec);

                    SolidBrush stetec = u.Vystrihnut ? cervena : siva;
                    if (u == vybrany)
                        stetec = zlta;

                    g.FillRectangle(stetec, x1, 0, Math.Max(1, x2 - x1), vyska);
                }
            }

            // 2. vlna - pre každý stĺpec pixelov najhlasnejší kúsok
            using (Pen pero = new Pen(Color.FromArgb(90, 170, 255)))
            {
                for (int x = 0; x < sirka; x++)
                {
                    int od = (int)((long)x * hlasitost.Length / sirka);
                    int po = (int)((long)(x + 1) * hlasitost.Length / sirka);
                    po = Math.Max(po, od + 1);

                    float maximum = 0;
                    for (int i = od; i < po && i < hlasitost.Length; i++)
                    {
                        if (hlasitost[i] > maximum)
                            maximum = hlasitost[i];
                    }

                    int v = (int)(VyskaVlny(maximum) * stred);
                    g.DrawLine(pero, x, stred - v, x, stred + v);
                }
            }

            // 3. čiara prahu
            int prahY = (int)(VyskaZDecibelov(tbPrah.Value) * stred);
            using (Pen ciarkovane = new Pen(Color.Orange))
            {
                ciarkovane.DashStyle = DashStyle.Dash;
                g.DrawLine(ciarkovane, 0, stred - prahY, sirka, stred - prahY);
                g.DrawLine(ciarkovane, 0, stred + prahY, sirka, stred + prahY);
            }
        }

        // Vlna sa kreslí v decibeloch (-60 až 0 dB), aby bola viditeľná aj tichá reč
        private float VyskaVlny(float hodnota)
        {
            return VyskaZDecibelov(DetektorTicha.NaDecibely(hodnota));
        }

        private float VyskaZDecibelov(double db)
        {
            double v = (db + 60) / 60.0;
            return (float)Math.Max(0, Math.Min(1, v));
        }

        // Prepočet medzi časom (s) a pozíciou (px)
        private int CasNaX(double cas)
        {
            return (int)(cas / DlzkaVidea * pbVlna.ClientSize.Width);
        }

        private double XNaCas(int x)
        {
            return (double)x / pbVlna.ClientSize.Width * DlzkaVidea;
        }

        // Klik na vlnu vyberie úsek v tabuľke
        private void pbVlna_MouseClick(object sender, MouseEventArgs e)
        {
            int index = NajdiRiadok(e.X);
            dgvUseky.ClearSelection();

            if (index >= 0)
            {
                dgvUseky.Rows[index].Selected = true;
                dgvUseky.FirstDisplayedScrollingRowIndex = index;   // posunie tabuľku na ten riadok
            }
        }

        // Dvojklik prepne vystrihnúť / nechať
        private void pbVlna_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int index = NajdiRiadok(e.X);
            if (index < 0)
                return;

            DataGridViewCell bunka = dgvUseky.Rows[index].Cells[colVystrihnut.Index];
            bunka.Value = !(bool)bunka.Value;   // toto spustí aj dgvUseky_CellValueChanged
        }

        // Index riadku s úsekom na danej pozícii, alebo -1
        private int NajdiRiadok(int x)
        {
            if (hlasitost == null)
                return -1;

            double cas = XNaCas(x);
            for (int i = 0; i < dgvUseky.Rows.Count; i++)
            {
                Usek u = dgvUseky.Rows[i].Tag as Usek;
                if (u != null && cas >= u.Zaciatok && cas <= u.Koniec)
                    return i;
            }
            return -1;
        }

        private Usek VybranyUsek()
        {
            if (dgvUseky.SelectedRows.Count == 0)
                return null;
            return dgvUseky.SelectedRows[0].Tag as Usek;
        }

        // ---- Súhrn (koľko času ušetríš) ----

        // Prepočíta pôvodnú a novú dĺžku videa
        private void AktualizujSuhrn()
        {
            if (hlasitost == null)
            {
                lblPovodna.Text = "Pôvodná dĺžka: -";
                lblNova.Text = "Po strihu: -";
                lblUspora.Text = "Ušetríš: -";
                lblUseky.Text = "Tiché miesta:";
                return;
            }

            List<Usek> ponechat = DetektorTicha.UsekyNaPonechanie(ticheUseky, DlzkaVidea);
            double novaDlzka = ponechat.Sum(u => u.Dlzka);
            double usetrene = DlzkaVidea - novaDlzka;
            int percenta = (int)Math.Round(usetrene / DlzkaVidea * 100);
            int vystrihnutych = ticheUseky.Count(u => u.Vystrihnut);

            lblPovodna.Text = "Pôvodná dĺžka: " + FormatCas(DlzkaVidea);
            lblNova.Text = "Po strihu: " + FormatCas(novaDlzka);
            lblUspora.Text = $"Ušetríš: {FormatCas(usetrene)}  ({percenta} %)";
            lblUseky.Text = $"Tiché miesta: {ticheUseky.Count}, vystrihne sa {vystrihnutych}. Odškrtni tie, ktoré chceš nechať.";
        }

        // ---- Export videa ----

        private void btnExport_Click(object sender, EventArgs e)
        {
            Exportovat();
        }

        private void menuExportovat_Click(object sender, EventArgs e)
        {
            Exportovat();
        }

        // Kontroly pred exportom a spustenie exportu na pozadí
        private void Exportovat()
        {
            if (hlasitost == null)
            {
                MessageBox.Show("Najprv otvor video.", "Žiadne video", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (errorProvider.GetError(nudRezerva) != "")
            {
                MessageBox.Show("Najprv oprav nastavenia označené červeným výkričníkom.", "Chybné nastavenie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ticheUseky.Any(u => u.Vystrihnut))
            {
                MessageBox.Show("Nie je čo vystrihnúť - nie je označené žiadne tiché miesto.", "Nič na strihanie",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Usek> ponechat = DetektorTicha.UsekyNaPonechanie(ticheUseky, DlzkaVidea);

            saveFileDialog.InitialDirectory = Path.GetDirectoryName(cestaVidea);
            saveFileDialog.FileName = Path.GetFileNameWithoutExtension(cestaVidea) + "_bez_ticha.mp4";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            // pôvodné video sa nesmie prepísať
            if (string.Equals(Path.GetFullPath(saveFileDialog.FileName), Path.GetFullPath(cestaVidea),
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Nemôžeš uložiť video do toho istého súboru, z ktorého strihá. Zvoľ iný názov.",
                    "Rovnaký súbor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cestaExportu = saveFileDialog.FileName;
            usekyNaExport = ponechat;
            dlzkaPoStrihu = ponechat.Sum(u => u.Dlzka);
            vyrovnatHlasitost = chkHlasitost.Checked;

            ZapniOvladanie(false);
            progressBar.Value = 0;
            lblStav.Text = "Exportujem video...";
            bwExport.RunWorkerAsync(cmbKvalita.SelectedIndex);
        }

        // Export na pozadí. preset = rýchlosť, crf = kvalita (menšie číslo = lepší obraz)
        private void bwExport_DoWork(object sender, DoWorkEventArgs e)
        {
            int kvalita = (int)e.Argument;

            string preset;
            int crf;
            if (kvalita == 0)
            {
                preset = "veryfast";
                crf = 26;
            }
            else if (kvalita == 1)
            {
                preset = "fast";
                crf = 23;
            }
            else
            {
                preset = "slow";
                crf = 20;
            }

            // percentá sa posielajú do okna cez ReportProgress
            e.Result = FFmpeg.Exportuj(ffmpegCesta, cestaVidea, cestaExportu, usekyNaExport, preset, crf, vyrovnatHlasitost,
                percenta => bwExport.ReportProgress(percenta));
        }

        // Priebeh exportu do ProgressBaru
        private void bwExport_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar.Value = e.ProgressPercentage;
            lblStav.Text = $"Exportujem video... {e.ProgressPercentage} %";
        }

        // Export skončil - správa o výsledku
        private void bwExport_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            ZapniOvladanie(true);

            string chyba = e.Error != null ? e.Error.Message : e.Result as string;
            if (chyba != null)
            {
                progressBar.Value = 0;
                lblStav.Text = "Export zlyhal.";
                MessageBox.Show("Export sa nepodaril.\n\n" + chyba, "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            progressBar.Value = 100;
            lblStav.Text = "Hotovo! Uložené: " + cestaExportu;
            MessageBox.Show($"Video je hotové!\n\nNová dĺžka: {FormatCas(dlzkaPoStrihu)}\n{cestaExportu}",
                "Export dokončený", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (chkOtvoritPriecinok.Checked)
            {
                try
                {
                    Process.Start("explorer.exe", $"/select,\"{cestaExportu}\"");
                }
                catch (Exception)
                {
                    // Prieskumník sa neotvoril - video je aj tak uložené
                }
            }
        }

        // ---- Menu Pomoc a Koniec ----

        private void menuKoniec_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuAkoToFunguje_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "1. Otvor video (alebo ho pretiahni do okna).\n" +
                "2. Aplikácia prečíta zvuk, zobrazí zvukovú vlnu a sama zistí, čo je šum a čo reč.\n" +
                "3. Miesta, kde je zvuk pod oranžovou čiarou (prahom) dlhšie ako zadaný čas, označí červenou.\n" +
                "4. V tabuľke môžeš miesta, ktoré chceš nechať, odškrtnúť. Dvojklik na vlnu robí to isté.\n" +
                "5. Klikni na Exportovať a vznikne nové video bez tichých miest.\n\n" +
                "Tip: ak strih odsekáva konce slov, zväčši rezervu.",
                "Ako to funguje", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuOAplikacii_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Strihač ticha\n\n" +
                "Automaticky nájde a vystrihne tiché miesta z videa (vlogy, prednášky, podcasty).\n" +
                "Na prácu s videom používa bezplatný program FFmpeg.\n\n" +
                "Školský projekt - C# Windows Forms",
                "O aplikácii", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---- Pomocné metódy ----

        // Zapne / vypne ovládanie (počas práce je vypnuté)
        private void ZapniOvladanie(bool zapnut)
        {
            btnOtvorit.Enabled = zapnut;
            menuOtvorit.Enabled = zapnut;

            bool maVideo = zapnut && hlasitost != null;
            tbPrah.Enabled = maVideo;
            btnAuto.Enabled = maVideo;
            nudMinTicho.Enabled = maVideo;
            nudRezerva.Enabled = maVideo;
            dgvUseky.Enabled = maVideo;
            cmbKvalita.Enabled = maVideo;
            chkOtvoritPriecinok.Enabled = maVideo;
            chkHlasitost.Enabled = maVideo;
            btnExport.Enabled = maVideo;
            menuExportovat.Enabled = maVideo;
        }

        // Sekundy na čitateľný čas, napr. 75,3 -> 1:15.3
        private static string FormatCas(double sekundy)
        {
            TimeSpan cas = TimeSpan.FromSeconds(sekundy);
            if (cas.TotalHours >= 1)
                return cas.ToString(@"h\:mm\:ss");
            return cas.ToString(@"m\:ss\.f");
        }
    }
}
