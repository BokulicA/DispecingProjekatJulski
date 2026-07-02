using System.Collections.Generic;
using SlojPodataka.Klase;

namespace SlojPodataka.Interfejsi
{
    public interface IKorisnikRepo
    {
        List<Korisnik> DajSveKorisnike();
        Korisnik? DajKorisnikaPoID(int KorisnikID);
        Korisnik? DajKorisnikaPoKorisnickomImenu(string KorisnickoIme);
        bool NoviKorisnik(Korisnik objNoviKorisnik);
        bool ObrisiKorisnika(int KorisnikID);
        bool IzmeniKorisnika(int KorisnikID, Korisnik objNoviKorisnik);
    }
}
