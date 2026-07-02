using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models
{
    public class NoviNalogModel
    {
        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100, ErrorMessage = "Naziv može imati maksimalno 100 karaktera.")]
        [Display(Name = "Naziv")]
        public string Naziv { get; set; }

        [Required(ErrorMessage = "Polazna destinacija je obavezna.")]
        [StringLength(100, ErrorMessage = "Polazna destinacija može imati maksimalno 100 karaktera.")]
        [Display(Name = "Polazna destinacija")]
        public string PolaznaDestinacija { get; set; }

        [Required(ErrorMessage = "Krajnja destinacija je obavezna.")]
        [StringLength(100, ErrorMessage = "Krajnja destinacija može imati maksimalno 100 karaktera.")]
        [Display(Name = "Krajnja destinacija")]
        public string KrajnjaDestinacija { get; set; }

        [Required(ErrorMessage = "Nosivost je obavezna.")]
        [Range(0.1, 100.0, ErrorMessage = "Nosivost mora biti između 0.1 i 100 tona.")]
        [Display(Name = "Nosivost (t)")]
        public decimal Nosivost { get; set; }

        // Master-detail (celina-deo): opcione usputne tacke rute naloga
        public List<TackaRuteModel> TackeRute { get; set; } = new();
    }
}
