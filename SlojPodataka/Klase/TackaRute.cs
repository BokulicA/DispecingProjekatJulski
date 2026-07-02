using System;

namespace SlojPodataka.Klase
{
    // Class: TackaRute - Usputna tacka (stanica) transportnog naloga
    // Responsibility:
    // - Predstavlja jednu stanicu na ruti naloga (utovar/istovar/tranzit).
    // - "Deo" u master-detail (celina-deo) odnosu prema TransportniNalog (celina).
    // Collaboration:
    // - Pripada tacno jednom TransportniNalog-u (FK NalogID), brise se kaskadno sa nalogom.
    public class TackaRute
    {
        private int _tackaID;
        private int _nalogID;
        private int _redniBroj;
        private string _lokacija;
        private string? _napomena;

        public int TackaID
        {
            get { return _tackaID; }
            set { _tackaID = value; }
        }

        public int NalogID
        {
            get { return _nalogID; }
            set { _nalogID = value; }
        }

        // Redosled tacke na ruti (1, 2, 3, ...)
        public int RedniBroj
        {
            get { return _redniBroj; }
            set { _redniBroj = value; }
        }

        public string Lokacija
        {
            get { return _lokacija; }
            set { _lokacija = value; }
        }

        public string? Napomena
        {
            get { return _napomena; }
            set { _napomena = value; }
        }

        public TransportniNalog Nalog { get; set; } = null!;
    }
}
