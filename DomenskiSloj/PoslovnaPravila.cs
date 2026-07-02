using System.Collections.Generic;
using System.Linq;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;



namespace DomenskiSloj
{
    public class PoslovnaPravila
    {
        private IKorisnikRepo _repoKorisnik;
        private IVozacRepo _repoVozac;
        private IKamionRepo _repoKamion;
        private ITransportniNalogRepo _repoTransportniNalog;

        public PoslovnaPravila(
            IKorisnikRepo repoKorisnik,
            IVozacRepo repoVozac,
            IKamionRepo repoKamion,
            ITransportniNalogRepo repoTransportniNalog)
        {
            _repoKorisnik = repoKorisnik;
            _repoVozac = repoVozac;
            _repoKamion = repoKamion;
            _repoTransportniNalog = repoTransportniNalog;
        }

        /// Pravila:

        // 1) Novi nalog kreira SAMO klijent; naziv i destinacije su obavezni
        public bool KreirajNalog(int korisnikId, string naziv, string polaznaDestinacija, string krajnjaDestinacija, decimal nosivost)
        {
            if (string.IsNullOrWhiteSpace(naziv))
            {
                LastError = "Naziv ne može biti prazan.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(polaznaDestinacija))
            {
                LastError = "Polazna destinacija ne može biti prazna.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(krajnjaDestinacija))
            {
                LastError = "Krajnja destinacija ne može biti prazna.";
                return false;
            }

            if (nosivost <= 0)
            {
                LastError = "Nosivost mora biti veća od nule.";
                return false;
            }

            var korisnik = _repoKorisnik.DajKorisnikaPoID(korisnikId);
            if (korisnik == null)
            {
                LastError = "Nepostojeći korisnik.";
                return false;
            }

            if (korisnik is not Klijent)
            {
                LastError = $"Samo klijent može kreirati nalog. Vaš tip: '{korisnik.TipKorisnika}'.";
                return false;
            }

            LastError = "";
            return true;
        }

        // 2) Dodelu naloga može izvršiti SAMO dispečer
        public bool ProveraDodeleDispecer(int korisnikId)
        {
            var korisnik = _repoKorisnik.DajKorisnikaPoID(korisnikId);
            if (korisnik == null)
            {
                LastError = "Nepostojeći korisnik.";
                return false;
            }

            if (korisnik is not Dispecer)
            {
                LastError = $"Samo dispečer može dodeliti nalog. Vaš tip: '{korisnik.TipKorisnika}'.";
                return false;
            }

            LastError = "";
            return true;
        }

        // 3) Provera nosivosti: nosivost kamiona >= nosivost naloga
        public bool ProveraNosivosti(int nalogId, string registracija)
        {
            // Dohvatanje nosivosti naloga
            var nalog = _repoTransportniNalog.DajNalogPoID(nalogId);
            if (nalog == null)
            {
                LastError = "Nalog ne postoji.";
                return false;
            }

            // Dohvatanje nosivosti kamiona
            var kamion = _repoKamion.DajKamionPoRegistraciji(registracija);
            if (kamion == null)
            {
                LastError = "Kamion ne postoji.";
                return false;
            }

            if (kamion.Nosivost < nalog.Nosivost)
            {
                LastError = $"Nosivost kamiona ({kamion.Nosivost} t) je manja od nosivosti naloga ({nalog.Nosivost} t).";
                return false;
            }

            LastError = "";
            return true;
        }

        // 4) Provera da li vozač postoji
        public bool ProveraVozaca(int vozacId)
        {
            var vozac = _repoVozac.DajVozacaPoID(vozacId);
            if (vozac == null)
            {
                LastError = "Vozač ne postoji.";
                return false;
            }

            LastError = "";
            return true;
        }

        // 5) Validacija tacaka rute (detalj naloga): svaka tacka mora imati lokaciju, redosled mora biti jedinstven
        public bool ValidacijaTackiRute(List<TackaRute> tackeRute)
        {
            if (tackeRute == null || tackeRute.Count == 0)
            {
                LastError = "";
                return true; // tacke rute su opcione
            }

            foreach (var tacka in tackeRute)
            {
                if (string.IsNullOrWhiteSpace(tacka.Lokacija))
                {
                    LastError = "Svaka tacka rute mora imati unetu lokaciju.";
                    return false;
                }
            }

            if (tackeRute.Select(t => t.RedniBroj).Distinct().Count() != tackeRute.Count)
            {
                LastError = "Redni brojevi tacaka rute moraju biti jedinstveni.";
                return false;
            }

            LastError = "";
            return true;
        }

        // 6) Validacija broja telefona vozača (mora imati 9 ili 10 cifara)
        public bool ValidacijaBrojaTelefona(string brojTelefona)
        {
            if (string.IsNullOrWhiteSpace(brojTelefona))
            {
                LastError = "Broj telefona ne može biti prazan.";
                return false;
            }

            string ociscen = brojTelefona.Trim();

            if (ociscen.Length != 10 && ociscen.Length != 9)
            {
                LastError = "Broj telefona mora imati ili 9 ili 10 cifara.";
                return false;
            }

            foreach (char c in ociscen)
            {
                if (!char.IsDigit(c))
                {
                    LastError = "Broj telefona mora sadržati samo cifre.";
                    return false;
                }
            }

            LastError = "";
            return true;
        }

        // 7) Validacija registracije kamiona (ne može biti prazna, min 7, max 10 karaktera)
        public bool ValidacijaRegistracije(string registracija)
        {
            if (string.IsNullOrWhiteSpace(registracija))
            {
                LastError = "Registracija ne može biti prazna.";
                return false;
            }

            string ociscena = registracija.Trim();

            if (ociscena.Length < 7)
            {
                LastError = "Registracija mora imati najmanje 7 karaktera.";
                return false;
            }

            if (ociscena.Length > 10)
            {
                LastError = "Registracija može imati najviše 10 karaktera.";
                return false;
            }

            LastError = "";
            return true;
        }

        public string LastError { get; private set; } = "";
    }
}

