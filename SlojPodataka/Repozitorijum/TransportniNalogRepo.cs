using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SlojPodataka.EF;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;

namespace SlojPodataka.Repozitorijum
{
    // EF Core implementacija repozitorijuma za transportne naloge
    public class TransportniNalogRepo : ITransportniNalogRepo
    {
        private readonly TransportNaloziContext _context;

        public TransportniNalogRepo(TransportNaloziContext context)
        {
            _context = context;
        }

        private IQueryable<TransportniNalog> Upit()
        {
            return _context.TransportniNalozi
                .Include(n => n.Klijent)
                .Include(n => n.Vozac)
                .Include(n => n.Kamion)
                .Include(n => n.TackeRute)
                .AsNoTracking();
        }

        // Mapiranje entiteta u DTO za prikaz
        private static NalogPregledDto MapDto(TransportniNalog n)
        {
            return new NalogPregledDto
            {
                NalogID = n.NalogID,
                Naziv = n.Naziv,
                PolaznaDestinacija = n.PolaznaDestinacija,
                KrajnjaDestinacija = n.KrajnjaDestinacija,
                Nosivost = n.Nosivost,
                KlijentID = n.KlijentID,
                Klijent = n.Klijent.Ime + " " + n.Klijent.Prezime,
                VozacID = n.VozacID,
                Vozac = n.Vozac == null ? null : n.Vozac.Ime + " " + n.Vozac.Prezime,
                Registracija = n.Registracija,
                DatumKreiranja = n.DatumKreiranja,
                Status = n.Status,
                TackeRute = n.TackeRute
                    .OrderBy(t => t.RedniBroj)
                    .Select(t => new TackaRuteDto
                    {
                        TackaID = t.TackaID,
                        RedniBroj = t.RedniBroj,
                        Lokacija = t.Lokacija,
                        Napomena = t.Napomena
                    })
                    .ToList()
            };
        }

        public List<NalogPregledDto> DajSveNaloge()
        {
            return Upit().AsEnumerable().Select(MapDto).ToList();
        }

        public List<NalogPregledDto> DajKreiraneNaloge()
        {
            return Upit().Where(n => n.Status == "Kreiran").AsEnumerable().Select(MapDto).ToList();
        }

        public List<NalogPregledDto> DajNalogePoKlijentu(int KlijentID)
        {
            return Upit().Where(n => n.KlijentID == KlijentID).AsEnumerable().Select(MapDto).ToList();
        }

        // Parametarska stampa
        public List<NalogPregledDto> DajNalogeFiltrirano(NalogFilter filter)
        {
            var upit = Upit();

            if (filter != null)
            {
                if (!string.IsNullOrWhiteSpace(filter.Status))
                    upit = upit.Where(n => n.Status == filter.Status);

                if (filter.KlijentID.HasValue)
                    upit = upit.Where(n => n.KlijentID == filter.KlijentID.Value);

                if (filter.VozacID.HasValue)
                    upit = upit.Where(n => n.VozacID == filter.VozacID.Value);

                if (filter.DatumOd.HasValue)
                    upit = upit.Where(n => n.DatumKreiranja >= filter.DatumOd.Value.Date);

                if (filter.DatumDo.HasValue)
                {
                    var datumDo = filter.DatumDo.Value.Date.AddDays(1).AddTicks(-1);
                    upit = upit.Where(n => n.DatumKreiranja <= datumDo);
                }

                if (!string.IsNullOrWhiteSpace(filter.PolaznaDestinacija))
                    upit = upit.Where(n => n.PolaznaDestinacija.Contains(filter.PolaznaDestinacija));

                if (!string.IsNullOrWhiteSpace(filter.KrajnjaDestinacija))
                    upit = upit.Where(n => n.KrajnjaDestinacija.Contains(filter.KrajnjaDestinacija));
            }

            return upit.AsEnumerable()
                .Select(MapDto)
                .OrderByDescending(n => n.DatumKreiranja)
                .ToList();
        }

        public NalogPregledDto? DajNalogPoID(int NalogID)
        {
            var nalog = Upit().FirstOrDefault(n => n.NalogID == NalogID);
            return nalog == null ? null : MapDto(nalog);
        }

        public bool NoviTransportniNalog(TransportniNalog objNoviNalog)
        {
            objNoviNalog.DatumKreiranja = DateTime.Now;
            objNoviNalog.Status = "Kreiran";

            _context.TransportniNalozi.Add(objNoviNalog);
            return _context.SaveChanges() > 0;
        }

        // Master-detail insert: nalog (celina) + tacke rute (delovi) u jednoj transakciji.
        // Ako bilo koji korak ne uspe, ceo unos se ponistava (rollback) - nema "polovicnog" naloga bez tacaka rute.
        public bool NoviNalogSaTackamaRute(TransportniNalog objNoviNalog, List<TackaRute> tackeRute)
        {
            using var transakcija = _context.Database.BeginTransaction();
            try
            {
                objNoviNalog.DatumKreiranja = DateTime.Now;
                objNoviNalog.Status = "Kreiran";

                _context.TransportniNalozi.Add(objNoviNalog);
                _context.SaveChanges(); // generise NalogID (potreban kao FK za tacke rute)

                foreach (var tacka in tackeRute)
                    tacka.NalogID = objNoviNalog.NalogID;

                _context.TackeRute.AddRange(tackeRute);
                _context.SaveChanges();

                transakcija.Commit();
                return true;
            }
            catch
            {
                transakcija.Rollback();
                return false;
            }
        }

        public bool DodeliNalog(int NalogID, int VozacID, string Registracija)
        {
            var nalog = _context.TransportniNalozi.FirstOrDefault(n => n.NalogID == NalogID && n.Status == "Kreiran");
            if (nalog == null) return false;

            nalog.VozacID = VozacID;
            nalog.Registracija = Registracija;
            nalog.Status = "Dodeljen";

            return _context.SaveChanges() > 0;
        }

        public bool ObrisiNalog(int NalogID)
        {
            var nalog = _context.TransportniNalozi.FirstOrDefault(n => n.NalogID == NalogID && n.Status == "Kreiran");
            if (nalog == null) return false;

            _context.TransportniNalozi.Remove(nalog);
            return _context.SaveChanges() > 0;
        }
    }
}
