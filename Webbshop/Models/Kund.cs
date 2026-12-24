using System.ComponentModel.DataAnnotations;
namespace Webbshop.Models

{

    public class Kund
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Du måste skriva ditt namn")]
        public string Namn { get; set; } = string.Empty;
        [Required(ErrorMessage = "Du måste skriva din e-post")]
        [EmailAddress(ErrorMessage = "Ange en giltig e-postadress")]
        public string Epost { get; set; } = string.Empty;

        [Required(ErrorMessage = "Du måste skriva din adress")]
        public string Adress { get; set; } = string.Empty;

    }
}
