namespace StrihacTicha
{
    // Výsledok automatickej analýzy zvuku
    public class AnalyzaZvuku
    {
        public double SumDb { get; set; }    // hladina šumu pozadia (tiché miesta)
        public double RecDb { get; set; }    // bežná hlasitosť reči
        public double PrahDb { get; set; }   // navrhnutý prah ticha

        // Ak sa reč od šumu líši menej ako o 10 dB, ticho sa nedá spoľahlivo určiť
        public bool JeRozdielDostatocny
        {
            get { return RecDb - SumDb >= 10; }
        }

        public AnalyzaZvuku(double sumDb, double recDb, double prahDb)
        {
            SumDb = sumDb;
            RecDb = recDb;
            PrahDb = prahDb;
        }
    }
}
