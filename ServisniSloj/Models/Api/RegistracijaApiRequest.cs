using System.ComponentModel.DataAnnotations;

namespace ServisniSloj.Models.Api
{
    public class RegistracijaApiRequest
    {
        [Required(ErrorMessage = "Ime je obavezno.")]
        [StringLength(30, ErrorMessage = "Ime može imati maksimalno 30 karaktera.")]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [StringLength(40, ErrorMessage = "Prezime može imati maksimalno 40 karaktera.")]
        public string Prezime { get; set; }

        [Required(ErrorMessage = "Korisničko ime je obavezno.")]
        [StringLength(20, ErrorMessage = "Korisničko ime može imati maksimalno 20 karaktera.")]
        public string KorisnickoIme { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [StringLength(30, MinimumLength = 6, ErrorMessage = "Lozinka mora imati između 6 i 30 karaktera.")]
        public string Lozinka { get; set; }

        [Required(ErrorMessage = "Potvrda lozinke je obavezna.")]
        [Compare("Lozinka", ErrorMessage = "Lozinke se ne poklapaju.")]
        public string PotvrdaLozinke { get; set; }
    }
}
