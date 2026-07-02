using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using SlojPodataka.Interfejsi;
using SlojPodataka.Klase;

namespace SlojPodataka.Repozitorijum.Demo
{
    // Alternativna implementacija - ADO.NET (SqlClient) sa stored procedurama
    public class KorisnikRepoAdoNet : IKorisnikRepo
    {
        private readonly string _stringKonekcije;

        public KorisnikRepoAdoNet(string stringKonekcije)
        {
            _stringKonekcije = stringKonekcije;
        }

        private static Korisnik NapraviKorisnika(IDataRecord r)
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

            using var veza = new SqlConnection(_stringKonekcije);
            veza.Open();
            using var komanda = new SqlCommand("DajSveKorisnike", veza)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = komanda.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(NapraviKorisnika(reader));
            }

            return lista;
        }

        public Korisnik? DajKorisnikaPoID(int KorisnikID)
        {
            using var veza = new SqlConnection(_stringKonekcije);
            veza.Open();
            using var komanda = new SqlCommand("DajKorisnikaPoID", veza)
            {
                CommandType = CommandType.StoredProcedure
            };
            komanda.Parameters.Add("@KorisnikID", SqlDbType.Int).Value = KorisnikID;

            using var reader = komanda.ExecuteReader();
            return reader.Read() ? NapraviKorisnika(reader) : null;
        }

        public Korisnik? DajKorisnikaPoKorisnickomImenu(string KorisnickoIme)
        {
            using var veza = new SqlConnection(_stringKonekcije);
            veza.Open();
            using var komanda = new SqlCommand("DajKorisnikaPoKorisnickomImenu", veza)
            {
                CommandType = CommandType.StoredProcedure
            };
            komanda.Parameters.Add("@KorisnickoIme", SqlDbType.NVarChar).Value = KorisnickoIme;

            using var reader = komanda.ExecuteReader();
            return reader.Read() ? NapraviKorisnika(reader) : null;
        }

        public bool NoviKorisnik(Korisnik objNoviKorisnik)
        {
            using var veza = new SqlConnection(_stringKonekcije);
            veza.Open();
            using var komanda = new SqlCommand("NoviKorisnik", veza)
            {
                CommandType = CommandType.StoredProcedure
            };
            komanda.Parameters.Add("@Ime", SqlDbType.NVarChar).Value = objNoviKorisnik.Ime;
            komanda.Parameters.Add("@Prezime", SqlDbType.NVarChar).Value = objNoviKorisnik.Prezime;
            komanda.Parameters.Add("@KorisnickoIme", SqlDbType.NVarChar).Value = objNoviKorisnik.KorisnickoIme;
            komanda.Parameters.Add("@Lozinka", SqlDbType.NVarChar).Value = objNoviKorisnik.Lozinka;
            komanda.Parameters.Add("@TipKorisnika", SqlDbType.NVarChar).Value = objNoviKorisnik.TipKorisnika;

            return komanda.ExecuteNonQuery() > 0;
        }

        public bool ObrisiKorisnika(int KorisnikID)
        {
            using var veza = new SqlConnection(_stringKonekcije);
            veza.Open();
            using var komanda = new SqlCommand("ObrisiKorisnika", veza)
            {
                CommandType = CommandType.StoredProcedure
            };
            komanda.Parameters.Add("@KorisnikID", SqlDbType.Int).Value = KorisnikID;

            return komanda.ExecuteNonQuery() > 0;
        }

        public bool IzmeniKorisnika(int KorisnikID, Korisnik objNoviKorisnik)
        {
            using var veza = new SqlConnection(_stringKonekcije);
            veza.Open();
            using var komanda = new SqlCommand("IzmeniKorisnika", veza)
            {
                CommandType = CommandType.StoredProcedure
            };
            komanda.Parameters.Add("@KorisnikID", SqlDbType.Int).Value = KorisnikID;
            komanda.Parameters.Add("@Ime", SqlDbType.NVarChar).Value = objNoviKorisnik.Ime;
            komanda.Parameters.Add("@Prezime", SqlDbType.NVarChar).Value = objNoviKorisnik.Prezime;
            komanda.Parameters.Add("@KorisnickoIme", SqlDbType.NVarChar).Value = objNoviKorisnik.KorisnickoIme;
            komanda.Parameters.Add("@Lozinka", SqlDbType.NVarChar).Value = objNoviKorisnik.Lozinka;

            return komanda.ExecuteNonQuery() > 0;
        }
    }
}
