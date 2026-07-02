using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models.Api
{
    public class DodeliNalogApiRequest
    {
        [Required(ErrorMessage = "KorisnikID dispečera je obavezan.")]
        public int KorisnikID { get; set; }

        [Required(ErrorMessage = "Morate izabrati vozača.")]
        public int VozacID { get; set; }

        [Required(ErrorMessage = "Morate izabrati kamion.")]
        public string Registracija { get; set; }
    }
}
