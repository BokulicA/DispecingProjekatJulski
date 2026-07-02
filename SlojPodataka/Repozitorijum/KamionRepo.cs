using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SlojPodataka.EF;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;

namespace SlojPodataka.Repozitorijum
{
    // EF Core implementacija repozitorijuma za kamione
    public class KamionRepo : IKamionRepo
    {
        private readonly TransportNaloziContext _context;

        public KamionRepo(TransportNaloziContext context)
        {
            _context = context;
        }

        public List<Kamion> DajSveKamione()
        {
            return _context.Kamioni.AsNoTracking().ToList();
        }

        public Kamion? DajKamionPoRegistraciji(string Registracija)
        {
            return _context.Kamioni.AsNoTracking().FirstOrDefault(k => k.Registracija == Registracija);
        }

        public bool NoviKamion(Kamion objNoviKamion)
        {
            _context.Kamioni.Add(objNoviKamion);
            return _context.SaveChanges() > 0;
        }

        public bool ObrisiKamion(string Registracija)
        {
            var kamion = _context.Kamioni.Find(Registracija);
            if (kamion == null) return false;

            _context.Kamioni.Remove(kamion);
            return _context.SaveChanges() > 0;
        }

        public bool IzmeniKamion(string Registracija, Kamion objNoviKamion)
        {
            var kamion = _context.Kamioni.Find(Registracija);
            if (kamion == null) return false;

            kamion.Marka = objNoviKamion.Marka;
            kamion.Nosivost = objNoviKamion.Nosivost;

            return _context.SaveChanges() > 0;
        }
    }
}
