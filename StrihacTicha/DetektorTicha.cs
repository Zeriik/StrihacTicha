using System;
using System.Collections.Generic;

namespace StrihacTicha
{
    // Výpočty na hľadanie ticha
    public static class DetektorTicha
    {
        // Zvuk je rozdelený na kúsky po 10 ms
        public const double DlzkaOkna = 0.01;

        // Prevod hlasitosti (0 až 1) na decibely
        public static double NaDecibely(float hlasitost)
        {
            // logaritmus nuly neexistuje
            if (hlasitost < 0.00001f)
                return -100;

            return 20 * Math.Log10(hlasitost);
        }

        // Zistí hladinu šumu (10 % najtichších kúskov) a reči (10 % najhlasnejších)
        // a navrhne prah na tretine cesty od šumu k reči
        public static AnalyzaZvuku AnalyzujZvuk(float[] hlasitost)
        {
            double[] decibely = new double[hlasitost.Length];
            for (int i = 0; i < hlasitost.Length; i++)
            {
                decibely[i] = Math.Max(-60, NaDecibely(hlasitost[i]));
            }

            // zoradenie od najtichšieho po najhlasnejší
            Array.Sort(decibely);

            double sum = decibely[(int)(decibely.Length * 0.10)];
            double rec = decibely[(int)(decibely.Length * 0.90)];

            // prah bližšie k šumu, aby sa neodstrihli tiché konce slov
            double prah = sum + (rec - sum) / 3;

            return new AnalyzaZvuku(sum, rec, prah);
        }

        // Nájde úseky tichšie ako prah, ktoré sú dlhšie ako minDlzka.
        // Rezerva sa odpočíta z oboch strán, aby strih neodsekol slovo.
        public static List<Usek> NajdiTicho(float[] hlasitost, double prahDb, double minDlzka, double rezerva)
        {
            List<Usek> vysledok = new List<Usek>();
            int zaciatokTicha = -1;   // -1 znamená "práve nie sme v tichu"

            // cyklus ide o 1 ďalej, aby sa ukončilo aj ticho na konci videa
            for (int i = 0; i <= hlasitost.Length; i++)
            {
                bool jeTicho = i < hlasitost.Length && NaDecibely(hlasitost[i]) < prahDb;

                if (jeTicho && zaciatokTicha == -1)
                {
                    // ticho začalo
                    zaciatokTicha = i;
                }
                else if (!jeTicho && zaciatokTicha != -1)
                {
                    // ticho skončilo - prevod na sekundy
                    double od = zaciatokTicha * DlzkaOkna;
                    double po = i * DlzkaOkna;

                    if (po - od >= minDlzka)
                    {
                        od += rezerva;
                        po -= rezerva;
                        vysledok.Add(new Usek(od, po));
                    }

                    zaciatokTicha = -1;
                }
            }

            return vysledok;
        }

        // Vráti časti videa, ktoré zostanú (opak tichých úsekov)
        public static List<Usek> UsekyNaPonechanie(List<Usek> ticho, double dlzkaVidea)
        {
            List<Usek> ponechat = new List<Usek>();
            double aktualnyCas = 0;

            foreach (Usek t in ticho)
            {
                if (!t.Vystrihnut)
                    continue;

                if (t.Zaciatok > aktualnyCas)
                    ponechat.Add(new Usek(aktualnyCas, t.Zaciatok));

                aktualnyCas = t.Koniec;
            }

            if (aktualnyCas < dlzkaVidea)
                ponechat.Add(new Usek(aktualnyCas, dlzkaVidea));

            return ponechat;
        }
    }
}
