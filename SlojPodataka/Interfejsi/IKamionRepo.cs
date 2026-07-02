using System.Collections.Generic;
using SlojPodataka.Klase;

namespace SlojPodataka.Interfejsi
{
    public interface IKamionRepo
    {
        List<Kamion> DajSveKamione();
        Kamion? DajKamionPoRegistraciji(string Registracija);
        bool NoviKamion(Kamion objNoviKamion);
        bool ObrisiKamion(string Registracija);
        bool IzmeniKamion(string Registracija, Kamion objNoviKamion);
    }
}
