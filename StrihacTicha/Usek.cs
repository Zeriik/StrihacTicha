namespace StrihacTicha
{
    // Časový úsek videa v sekundách (od - do)
    public class Usek
    {
        public double Zaciatok { get; set; }   // v sekundách
        public double Koniec { get; set; }     // v sekundách

        // Používateľ môže strih v tabuľke zrušiť
        public bool Vystrihnut { get; set; } = true;

        public double Dlzka
        {
            get { return Koniec - Zaciatok; }
        }

        public Usek(double zaciatok, double koniec)
        {
            Zaciatok = zaciatok;
            Koniec = koniec;
        }
    }
}
