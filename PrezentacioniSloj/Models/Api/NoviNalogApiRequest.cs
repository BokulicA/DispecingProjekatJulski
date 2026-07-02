using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models.Api
{
    public class NoviNalogApiRequest
    {
        [Required(ErrorMessage = "KlijentID je obavezan.")]
        public int KlijentID { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100, ErrorMessage = "Naziv može imati maksimalno 100 karaktera.")]
        public string Naziv { get; set; }

        [Required(ErrorMessage = "Polazna destinacija je obavezna.")]
        [StringLength(100, ErrorMessage = "Polazna destinacija može imati maksimalno 100 karaktera.")]
        public string PolaznaDestinacija { get; set; }

        [Required(ErrorMessage = "Krajnja destinacija je obavezna.")]
        [StringLength(100, ErrorMessage = "Krajnja destinacija može imati maksimalno 100 karaktera.")]
        public string KrajnjaDestinacija { get; set; }

        [Required(ErrorMessage = "Nosivost je obavezna.")]
        [Range(0.1, 100.0, ErrorMessage = "Nosivost mora biti između 0.1 i 100 tona.")]
        public decimal Nosivost { get; set; }
    }
}
