using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models
{
    public class IzmeniKorisnikModel
    {
        [Required]
        public int KorisnikID { get; set; }

        [Required(ErrorMessage = "Ime je obavezno.")]
        [StringLength(30, ErrorMessage = "Ime može imati maksimalno 30 karaktera.")]
        [Display(Name = "Ime")]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [StringLength(40, ErrorMessage = "Prezime može imati maksimalno 40 karaktera.")]
        [Display(Name = "Prezime")]
        public string Prezime { get; set; }

        [Required(ErrorMessage = "Korisničko ime je obavezno.")]
        [StringLength(20, ErrorMessage = "Korisničko ime može imati maksimalno 20 karaktera.")]
        [Display(Name = "Korisničko ime")]
        public string KorisnickoIme { get; set; }

        [Display(Name = "Tip korisnika")]
        public string TipKorisnika { get; set; }
    }
}
