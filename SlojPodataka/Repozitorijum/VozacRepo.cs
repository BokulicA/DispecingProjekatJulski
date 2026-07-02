using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SlojPodataka.EF;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;

namespace SlojPodataka.Repozitorijum
{
    // EF Core implementacija repozitorijuma za vozace
    public class VozacRepo : IVozacRepo
    {
        private readonly TransportNaloziContext _context;

        public VozacRepo(TransportNaloziContext context)
        {
            _context = context;
        }

        public List<Vozac> DajSveVozace()
        {
            return _context.Vozaci.AsNoTracking().ToList();
        }

        public Vozac? DajVozacaPoID(int VozacID)
        {
            return _context.Vozaci.AsNoTracking().FirstOrDefault(v => v.VozacID == VozacID);
        }

        public bool NoviVozac(Vozac objNoviVozac)
        {
            _context.Vozaci.Add(objNoviVozac);
            return _context.SaveChanges() > 0;
        }

        public bool ObrisiVozaca(int VozacID)
        {
            var vozac = _context.Vozaci.Find(VozacID);
            if (vozac == null) return false;

            _context.Vozaci.Remove(vozac);
            return _context.SaveChanges() > 0;
        }

        public bool IzmeniVozaca(int VozacID, Vozac objNoviVozac)
        {
            var vozac = _context.Vozaci.Find(VozacID);
            if (vozac == null) return false;

            vozac.Ime = objNoviVozac.Ime;
            vozac.Prezime = objNoviVozac.Prezime;
            vozac.BrojTelefona = objNoviVozac.BrojTelefona;

            return _context.SaveChanges() > 0;
        }
    }
}
