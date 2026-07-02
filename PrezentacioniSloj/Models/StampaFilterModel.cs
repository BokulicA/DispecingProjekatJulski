using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PrezentacioniSloj.Models
{
    public class StampaFilterModel
    {
        [Display(Name = "Status")]
        public string? Status { get; set; }

        [Display(Name = "Klijent")]
        public int? KlijentID { get; set; }

        [Display(Name = "Vozač")]
        public int? VozacID { get; set; }

        [Display(Name = "Datum od")]
        [DataType(DataType.Date)]
        public DateTime? DatumOd { get; set; }

        [Display(Name = "Datum do")]
        [DataType(DataType.Date)]
        public DateTime? DatumDo { get; set; }

        [Display(Name = "Polazna destinacija")]
        public string? PolaznaDestinacija { get; set; }

        [Display(Name = "Krajnja destinacija")]
        public string? KrajnjaDestinacija { get; set; }

        public List<TransportniNalogViewModel>? Rezultati { get; set; }
    }
}
