using System.ComponentModel.DataAnnotations;

namespace ServisniSloj.Models.Api
{
    public class PrijavaApiRequest
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno.")]
        public string KorisnickoIme { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        public string Lozinka { get; set; }
    }
}
