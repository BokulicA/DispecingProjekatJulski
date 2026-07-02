using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SlojPodataka.EF;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;

namespace SlojPodataka.Repozitorijum
{
    // EF Core implementacija repozitorijuma za korisnike
    public class KorisnikRepo : IKorisnikRepo
    {
        private readonly TransportNaloziContext _context;

        public KorisnikRepo(TransportNaloziContext context)
        {
            _context = context;
        }

        public List<Korisnik> DajSveKorisnike()
        {
            return _context.Korisnici.AsNoTracking().ToList();
        }

        public Korisnik? DajKorisnikaPoID(int KorisnikID)
        {
            return _context.Korisnici.AsNoTracking().FirstOrDefault(k => k.KorisnikID == KorisnikID);
        }

        public Korisnik? DajKorisnikaPoKorisnickomImenu(string KorisnickoIme)
        {
            return _context.Korisnici.AsNoTracking().FirstOrDefault(k => k.KorisnickoIme == KorisnickoIme);
        }

        public bool NoviKorisnik(Korisnik objNoviKorisnik)
        {
            _context.Korisnici.Add(objNoviKorisnik);
            return _context.SaveChanges() > 0;
        }

        public bool ObrisiKorisnika(int KorisnikID)
        {
            var korisnik = _context.Korisnici.Find(KorisnikID);
            if (korisnik == null) return false;

            _context.Korisnici.Remove(korisnik);
            return _context.SaveChanges() > 0;
        }

        public bool IzmeniKorisnika(int KorisnikID, Korisnik objNoviKorisnik)
        {
            var korisnik = _context.Korisnici.Find(KorisnikID);
            if (korisnik == null) return false;

            korisnik.Ime = objNoviKorisnik.Ime;
            korisnik.Prezime = objNoviKorisnik.Prezime;
            korisnik.KorisnickoIme = objNoviKorisnik.KorisnickoIme;

            return _context.SaveChanges() > 0;
        }
    }
}
