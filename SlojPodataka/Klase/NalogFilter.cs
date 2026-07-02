using System;

namespace SlojPodataka.Klase
{
    // Filter za parametarsku stampu transportnih naloga
    public class NalogFilter
    {
        public string? Status { get; set; }
        public int? KlijentID { get; set; }
        public int? VozacID { get; set; }
        public DateTime? DatumOd { get; set; }
        public DateTime? DatumDo { get; set; }
        public string? PolaznaDestinacija { get; set; }
        public string? KrajnjaDestinacija { get; set; }
    }
}
