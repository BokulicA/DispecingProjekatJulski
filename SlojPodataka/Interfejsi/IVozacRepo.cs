using System.Collections.Generic;
using SlojPodataka.Klase;

namespace SlojPodataka.Interfejsi
{
    public interface IVozacRepo
    {
        List<Vozac> DajSveVozace();
        Vozac? DajVozacaPoID(int VozacID);
        bool NoviVozac(Vozac objNoviVozac);
        bool ObrisiVozaca(int VozacID);
        bool IzmeniVozaca(int VozacID, Vozac objNoviVozac);
    }
}
