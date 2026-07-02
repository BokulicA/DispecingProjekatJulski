using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models
{
    public class NoviKamionModel
    {
        [Required(ErrorMessage = "Registracija je obavezna.")]
        [StringLength(10, MinimumLength = 7, ErrorMessage = "Registracija mora imati između 7 i 10 karaktera.")]
        [Display(Name = "Registracija")]
        public string Registracija { get; set; }

        [Required(ErrorMessage = "Marka je obavezna.")]
        [StringLength(50, ErrorMessage = "Marka može imati maksimalno 50 karaktera.")]
        [Display(Name = "Marka")]
        public string Marka { get; set; }

        [Required(ErrorMessage = "Nosivost je obavezna.")]
        [Range(0.1, 100.0, ErrorMessage = "Nosivost mora biti između 0.1 i 100 tona.")]
        [Display(Name = "Nosivost (t)")]
        public decimal Nosivost { get; set; }
    }
}
