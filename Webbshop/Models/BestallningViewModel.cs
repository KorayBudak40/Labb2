namespace Webbshop.Models
{
    public class BestallningViewModel
    {
        public Kund Kund { get; set; } = new Kund();

        public int ValdProduktId { get; set; }

        public int Antal { get; set; }

        public bool Presentinslagning { get; set; }

        public List<Produkt> Produkter { get; set; } = new List<Produkt>();

        public decimal Totalpris { get; set; }
        public string ProduktNamn { get; set; } = string.Empty;

    }
}
