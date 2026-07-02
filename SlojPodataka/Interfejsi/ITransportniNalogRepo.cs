using System.Collections.Generic;
using SlojPodataka.Klase;

namespace SlojPodataka.Interfejsi
{
    public interface ITransportniNalogRepo
    {
        List<NalogPregledDto> DajSveNaloge();
        List<NalogPregledDto> DajKreiraneNaloge();
        List<NalogPregledDto> DajNalogePoKlijentu(int KlijentID);
        List<NalogPregledDto> DajNalogeFiltrirano(NalogFilter filter);
        NalogPregledDto? DajNalogPoID(int NalogID);
        bool NoviTransportniNalog(TransportniNalog objNoviNalog);
        bool NoviNalogSaTackamaRute(TransportniNalog objNoviNalog, List<TackaRute> tackeRute);
        bool DodeliNalog(int NalogID, int VozacID, string Registracija);
        bool ObrisiNalog(int NalogID);
    }
}
