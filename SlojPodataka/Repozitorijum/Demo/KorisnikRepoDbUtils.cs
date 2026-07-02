using System;
using System.Collections.Generic;
using System.Data;
using DBUtils;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;

namespace SlojPodataka.Repozitorijum.Demo
{
    public class KorisnikRepoDbUtils : TabelaKlasa, IKorisnikRepo
    {
        public KorisnikRepoDbUtils(string stringKonekcije)
            : base(new KonekcijaKlasa(stringKonekcije), "Korisnik")
        {
        }

        private static string Escape(string vrednost) => vrednost.Replace("'", "''");

        private static Korisnik NapraviKorisnika(DataRow r)
        {
            string tip = r["TipKorisnika"].ToString() ?? "";

            Korisnik korisnik = tip switch
            {
                "Admin" => new Administrator(),
                "Dispečer" => new Dispecer(),
                _ => new Klijent()
            };

            korisnik.KorisnikID = Convert.ToInt32(r["KorisnikID"]);
            korisnik.Ime = r["Ime"].ToString() ?? "";
            korisnik.Prezime = r["Prezime"].ToString() ?? "";
            korisnik.KorisnickoIme = r["KorisnickoIme"].ToString() ?? "";
            korisnik.Lozinka = r["Lozinka"].ToString() ?? "";
            korisnik.TipKorisnika = tip;

            return korisnik;
        }

        public List<Korisnik> DajSveKorisnike()
        {
            var lista = new List<Korisnik>();

            Konekcija.OtvoriKonekciju();
            try
            {
                var ds = DajPodatke("SELECT * FROM Korisnik");
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    lista.Add(NapraviKorisnika(r));
                }
            }
            finally
            {
                Konekcija.ZatvoriKonekciju();
            }

            return lista;
        }

        public Korisnik? DajKorisnikaPoID(int KorisnikID)
        {
            Konekcija.OtvoriKonekciju();
            try
            {
                var ds = DajPodatke($"SELECT * FROM Korisnik WHERE KorisnikID = {KorisnikID}");
                return ds.Tables[0].Rows.Count > 0 ? NapraviKorisnika(ds.Tables[0].Rows[0]) : null;
            }
            finally
            {
                Konekcija.ZatvoriKonekciju();
            }
        }

        public Korisnik? DajKorisnikaPoKorisnickomImenu(string KorisnickoIme)
        {
            Konekcija.OtvoriKonekciju();
            try
            {
                var ds = DajPodatke($"SELECT * FROM Korisnik WHERE KorisnickoIme = '{Escape(KorisnickoIme)}'");
                return ds.Tables[0].Rows.Count > 0 ? NapraviKorisnika(ds.Tables[0].Rows[0]) : null;
            }
            finally
            {
                Konekcija.ZatvoriKonekciju();
            }
        }

        public bool NoviKorisnik(Korisnik objNoviKorisnik)
        {
            Konekcija.OtvoriKonekciju();
            try
            {
                return IzvrsiAzuriranje(
                    "INSERT INTO Korisnik (Ime, Prezime, KorisnickoIme, Lozinka, TipKorisnika) VALUES (" +
                    $"'{Escape(objNoviKorisnik.Ime)}', '{Escape(objNoviKorisnik.Prezime)}', " +
                    $"'{Escape(objNoviKorisnik.KorisnickoIme)}', '{Escape(objNoviKorisnik.Lozinka)}', " +
                    $"'{Escape(objNoviKorisnik.TipKorisnika)}')");
            }
            finally
            {
                Konekcija.ZatvoriKonekciju();
            }
        }

        public bool ObrisiKorisnika(int KorisnikID)
        {
            Konekcija.OtvoriKonekciju();
            try
            {
                return IzvrsiAzuriranje($"DELETE FROM Korisnik WHERE KorisnikID = {KorisnikID}");
            }
            finally
            {
                Konekcija.ZatvoriKonekciju();
            }
        }

        public bool IzmeniKorisnika(int KorisnikID, Korisnik objNoviKorisnik)
        {
            Konekcija.OtvoriKonekciju();
            try
            {
                return IzvrsiAzuriranje(
                    "UPDATE Korisnik SET " +
                    $"Ime = '{Escape(objNoviKorisnik.Ime)}', Prezime = '{Escape(objNoviKorisnik.Prezime)}', " +
                    $"KorisnickoIme = '{Escape(objNoviKorisnik.KorisnickoIme)}', Lozinka = '{Escape(objNoviKorisnik.Lozinka)}' " +
                    $"WHERE KorisnikID = {KorisnikID}");
            }
            finally
            {
                Konekcija.ZatvoriKonekciju();
            }
        }
    }
}
