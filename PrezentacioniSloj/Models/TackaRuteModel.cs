using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models
{
    public class TackaRuteModel
    {
        [Required(ErrorMessage = "Lokacija je obavezna.")]
        [StringLength(100, ErrorMessage = "Lokacija može imati maksimalno 100 karaktera.")]
        public string Lokacija { get; set; }

        [StringLength(200, ErrorMessage = "Napomena može imati maksimalno 200 karaktera.")]
        public string? Napomena { get; set; }
    }
}
