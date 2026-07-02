using System;
using System.Collections.Generic;

namespace SlojPodataka.Klase
{
    // Read-model za usputnu tacku rute (deo u master-detail prikazu naloga).
    public class TackaRuteDto
    {
        public int TackaID { get; set; }
        public int RedniBroj { get; set; }
        public string Lokacija { get; set; } = "";
        public string? Napomena { get; set; }
    }

    // Read-model za preglede transportnih naloga (spojeni prikaz Klijent/Vozac/Kamion).
    public class NalogPregledDto
    {
        public int NalogID { get; set; }
        public string Naziv { get; set; } = "";
        public string PolaznaDestinacija { get; set; } = "";
        public string KrajnjaDestinacija { get; set; } = "";
        public decimal Nosivost { get; set; }
        public int KlijentID { get; set; }
        public string Klijent { get; set; } = "";
        public int? VozacID { get; set; }
        public string? Vozac { get; set; }
        public string? Registracija { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string Status { get; set; } = "";

        // Master-detail (celina-deo): usputne tacke rute naloga
        public List<TackaRuteDto> TackeRute { get; set; } = new();
    }
}
