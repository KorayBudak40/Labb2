using Microsoft.AspNetCore.Mvc;
using Webbshop.Models;

namespace Webbshop.Controllers
{
    public class ProduktController : Controller
    {
        static IList<Produkt> produkts = new List<Produkt>
        {
            new Produkt() {Id = 1, Namn = "Lenovo ThinkPad X1", Beskrivning = "Bärbar Dator", Lagerantal = 15, Pris = 1299.99m},
            new Produkt() {Id = 2, Namn = "Macbook Pro", Beskrivning = "Bärbar Dator", Lagerantal = 5, Pris = 19999.99m},
            new Produkt() {Id = 3, Namn = "Iphone 14", Beskrivning = "Smartphone", Lagerantal = 20, Pris = 2999.99m},
            new Produkt() {Id = 4, Namn = "Samsung Galaxy S23", Beskrivning = "Smartphone", Lagerantal = 25, Pris = 8999.99m},
            new Produkt() {Id = 5, Namn = "Nintendo Switch OLED", Beskrivning = "Spelkonsol", Lagerantal = 10, Pris = 3499.99m}
        };

        public IActionResult Index()
        {  

            return View(produkts);
        }

        public IActionResult ViewBagDemo()
        {
            ViewBag.Name = "Korays Elektronik";
            ViewBag.AntalProdukter = produkts.Count;
            return View();

        }

        public IActionResult ViewDataDemo()
        {
            ViewData["Name"] = "Korays Elektronik";
            ViewData["AntalProdukter"] = produkts.Count;
            return View();
        }


    }
}
