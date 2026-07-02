using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models
{
    public class IzmeniVozacModel
    {
        [Required]
        public int VozacID { get; set; }

        [Required(ErrorMessage = "Ime je obavezno.")]
        [StringLength(30, ErrorMessage = "Ime može imati maksimalno 30 karaktera.")]
        [Display(Name = "Ime")]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [StringLength(40, ErrorMessage = "Prezime može imati maksimalno 40 karaktera.")]
        [Display(Name = "Prezime")]
        public string Prezime { get; set; }

        [Required(ErrorMessage = "Broj telefona je obavezan.")]
        [StringLength(10, MinimumLength = 9, ErrorMessage = "Broj telefona mora imati 9 ili 10 cifara.")]
        [RegularExpression(@"^\d{9,10}$", ErrorMessage = "Broj telefona mora sadržati samo cifre.")]
        [Display(Name = "Broj telefona")]
        public string BrojTelefona { get; set; }
    }
}
