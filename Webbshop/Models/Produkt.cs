namespace Webbshop.Models
{
    public class Produkt
    {
        public int Id { get; set; }
        public string Namn { get; set; } = string.Empty;
        public string Beskrivning { get; set; } = string.Empty;
        public decimal Pris {  get; set; }
        public int Lagerantal { get; set; }

    }
}
