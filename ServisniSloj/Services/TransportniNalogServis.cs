using DomenskiSloj;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;
using System.Collections.Generic;
using System.Linq;

namespace AplikacioniSloj
{
    public class TransportniNalogServis
    {
        private ITransportniNalogRepo _repo;
        private PoslovnaPravila _poslovnaPravila;
        public string? LastError { get; private set; }

        public TransportniNalogServis(ITransportniNalogRepo repo, PoslovnaPravila poslovnaPravila)
        {
            _repo = repo;
            _poslovnaPravila = poslovnaPravila;
            LastError = null;
        }

        public List<NalogPregledDto> Prikazi()
        {
            return _repo.DajSveNaloge();
        }

        public List<NalogPregledDto> PrikaziKreirane()
        {
            return _repo.DajKreiraneNaloge();
        }

        public List<NalogPregledDto> PrikaziPoKlijentu(int klijentId)
        {
            return _repo.DajNalogePoKlijentu(klijentId);
        }

        // Parametarska stampa
        public List<NalogPregledDto> PrikaziFiltrirano(NalogFilter filter)
        {
            return _repo.DajNalogeFiltrirano(filter);
        }

        public NalogPregledDto? PrikaziPoID(int nalogId)
        {
            return _repo.DajNalogPoID(nalogId);
        }

        public bool Dodaj(int korisnikId, string naziv, string polaznaDestinacija, string krajnjaDestinacija, decimal nosivost,
            List<(string Lokacija, string? Napomena)>? tackeRute = null)
        {
            // Validacija poslovnih pravila
            if (!_poslovnaPravila.KreirajNalog(korisnikId, naziv, polaznaDestinacija, krajnjaDestinacija, nosivost))
            {
                LastError = _poslovnaPravila.LastError;
                return false;
            }

            // Master-detail (celina-deo): pretvaranje unetih tacaka rute u entitete sa redosledom
            var tacke = (tackeRute ?? new List<(string Lokacija, string? Napomena)>())
                .Select((t, i) => new TackaRute { RedniBroj = i + 1, Lokacija = t.Lokacija, Napomena = t.Napomena })
                .ToList();

            if (!_poslovnaPravila.ValidacijaTackiRute(tacke))
            {
                LastError = _poslovnaPravila.LastError;
                return false;
            }

            TransportniNalog noviNalog = new TransportniNalog
            {
                Naziv = naziv,
                PolaznaDestinacija = polaznaDestinacija,
                KrajnjaDestinacija = krajnjaDestinacija,
                Nosivost = nosivost,
                KlijentID = korisnikId
            };

            // Unos naloga i tacaka rute u jednoj transakciji (vidi TransportniNalogRepo.NoviNalogSaTackamaRute)
            var ok = _repo.NoviNalogSaTackamaRute(noviNalog, tacke);
            if (!ok) LastError = "Nalog nije kreiran.";
            return ok;
        }

        public bool Dodeli(int nalogId, int korisnikId, int vozacId, string registracija)
        {
            // 1. Provera da li je korisnik dispecer
            if (!_poslovnaPravila.ProveraDodeleDispecer(korisnikId))
            {
                LastError = _poslovnaPravila.LastError;
                return false;
            }

            // 2. Provera da li vozac postoji
            if (!_poslovnaPravila.ProveraVozaca(vozacId))
            {
                LastError = _poslovnaPravila.LastError;
                return false;
            }

            // 3. Provera nosivosti
            if (!_poslovnaPravila.ProveraNosivosti(nalogId, registracija))
            {
                LastError = _poslovnaPravila.LastError;
                return false;
            }

            // 4. Dodela naloga
            var ok = _repo.DodeliNalog(nalogId, vozacId, registracija);
            if (!ok) LastError = "Nalog nije moguće dodeliti (možda je već dodeljen ili status nije 'Kreiran').";
            return ok;
        }

        // Brisanje naloga - dozvoljeno samo dok je status "Kreiran" (još nije dodeljen vozaču)
        public bool Obrisi(int nalogId)
        {
            var ok = _repo.ObrisiNalog(nalogId);
            if (!ok) LastError = "Nalog nije moguće obrisati (mora postojati i imati status 'Kreiran').";
            return ok;
        }
    }
}
