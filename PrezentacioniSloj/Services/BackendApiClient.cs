using PrezentacioniSloj.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace PrezentacioniSloj.Services
{
    // Jedina tacka kroz koju PrezentacioniSloj pristupa podacima - HTTP poziv ka ServisniSloj (REST API).
    // Metode oponasaju stari API Servisi klasa (Prikazi/Dodaj/Izmeni/Obrisi + LastError) radi lakseg poziva iz kontrolera.
    public class BackendApiClient
    {
        private readonly HttpClient _http;
        public string? LastError { get; private set; }

        public BackendApiClient(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("BackendApi");
        }

        // ===== Korisnici =====

        public async Task<List<KorisnikViewModel>> DajSveKorisnikeAsync() =>
            await _http.GetFromJsonAsync<List<KorisnikViewModel>>("api/korisnici") ?? new();

        public async Task<KorisnikViewModel?> DajKorisnikaPoIDAsync(int id)
        {
            var response = await _http.GetAsync($"api/korisnici/{id}");
            return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<KorisnikViewModel>() : null;
        }

        public Task<bool> DodajKorisnikaAsync(NoviKorisnikModel model) => PostAsync("api/korisnici", model);

        public Task<bool> IzmeniKorisnikaAsync(IzmeniKorisnikModel model) => PutAsync($"api/korisnici/{model.KorisnikID}", model);

        public Task<bool> ObrisiKorisnikaAsync(int id) => DeleteAsync($"api/korisnici/{id}");

        public async Task<KorisnikViewModel?> PrijaviAsync(string korisnickoIme, string lozinka)
        {
            var response = await _http.PostAsJsonAsync("api/korisnici/prijava", new { KorisnickoIme = korisnickoIme, Lozinka = lozinka });
            if (!response.IsSuccessStatusCode)
            {
                LastError = await ReadErrorAsync(response);
                return null;
            }
            LastError = null;
            return await response.Content.ReadFromJsonAsync<KorisnikViewModel>();
        }

        public Task<bool> RegistrujAsync(string ime, string prezime, string korisnickoIme, string lozinka, string potvrdaLozinke) =>
            PostAsync("api/korisnici/registracija", new { Ime = ime, Prezime = prezime, KorisnickoIme = korisnickoIme, Lozinka = lozinka, PotvrdaLozinke = potvrdaLozinke });

        // ===== Vozaci =====

        public async Task<List<VozacViewModel>> DajSveVozaceAsync() =>
            await _http.GetFromJsonAsync<List<VozacViewModel>>("api/vozaci") ?? new();

        public async Task<VozacViewModel?> DajVozacaPoIDAsync(int id)
        {
            var response = await _http.GetAsync($"api/vozaci/{id}");
            return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<VozacViewModel>() : null;
        }

        public Task<bool> DodajVozacaAsync(NoviVozacModel model) => PostAsync("api/vozaci", model);

        public Task<bool> IzmeniVozacaAsync(IzmeniVozacModel model) => PutAsync($"api/vozaci/{model.VozacID}", model);

        public Task<bool> ObrisiVozacaAsync(int id) => DeleteAsync($"api/vozaci/{id}");

        // ===== Kamioni =====

        public async Task<List<KamionViewModel>> DajSveKamioneAsync() =>
            await _http.GetFromJsonAsync<List<KamionViewModel>>("api/kamioni") ?? new();

        public async Task<KamionViewModel?> DajKamionPoRegistracijiAsync(string registracija)
        {
            var response = await _http.GetAsync($"api/kamioni/{Uri.EscapeDataString(registracija)}");
            return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<KamionViewModel>() : null;
        }

        public Task<bool> DodajKamionAsync(NoviKamionModel model) => PostAsync("api/kamioni", model);

        public Task<bool> IzmeniKamionAsync(IzmeniKamionModel model) => PutAsync($"api/kamioni/{Uri.EscapeDataString(model.Registracija)}", model);

        public Task<bool> ObrisiKamionAsync(string registracija) => DeleteAsync($"api/kamioni/{Uri.EscapeDataString(registracija)}");

        // ===== Nalozi =====

        public Task<List<TransportniNalogViewModel>> DajSveNalogeAsync() => DajNalogeAsync();

        public Task<List<TransportniNalogViewModel>> DajKreiraneNalogeAsync() => DajNalogeAsync(status: "Kreiran");

        public Task<List<TransportniNalogViewModel>> DajNalogePoKlijentuAsync(int klijentId) => DajNalogeAsync(klijentId: klijentId);

        public Task<List<TransportniNalogViewModel>> DajNalogeFiltriranoAsync(StampaFilterModel filter) => DajNalogeAsync(
            status: filter.Status,
            klijentId: filter.KlijentID,
            vozacId: filter.VozacID,
            datumOd: filter.DatumOd,
            datumDo: filter.DatumDo,
            polaznaDestinacija: filter.PolaznaDestinacija,
            krajnjaDestinacija: filter.KrajnjaDestinacija);

        private async Task<List<TransportniNalogViewModel>> DajNalogeAsync(
            string? status = null,
            int? klijentId = null,
            int? vozacId = null,
            DateTime? datumOd = null,
            DateTime? datumDo = null,
            string? polaznaDestinacija = null,
            string? krajnjaDestinacija = null)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(status)) query.Add($"status={Uri.EscapeDataString(status)}");
            if (klijentId.HasValue) query.Add($"klijentID={klijentId.Value}");
            if (vozacId.HasValue) query.Add($"vozacID={vozacId.Value}");
            if (datumOd.HasValue) query.Add($"datumOd={datumOd.Value:yyyy-MM-dd}");
            if (datumDo.HasValue) query.Add($"datumDo={datumDo.Value:yyyy-MM-dd}");
            if (!string.IsNullOrWhiteSpace(polaznaDestinacija)) query.Add($"polaznaDestinacija={Uri.EscapeDataString(polaznaDestinacija)}");
            if (!string.IsNullOrWhiteSpace(krajnjaDestinacija)) query.Add($"krajnjaDestinacija={Uri.EscapeDataString(krajnjaDestinacija)}");

            var url = "api/nalozi" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            var nalozi = await _http.GetFromJsonAsync<List<NalogApiDto>>(url) ?? new();
            return nalozi.Select(MapNalogVM).ToList();
        }

        public async Task<TransportniNalogViewModel?> DajNalogPoIDAsync(int id)
        {
            var response = await _http.GetAsync($"api/nalozi/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var dto = await response.Content.ReadFromJsonAsync<NalogApiDto>();
            return dto == null ? null : MapNalogVM(dto);
        }

        public Task<bool> DodajNalogAsync(int klijentId, string naziv, string polaznaDestinacija, string krajnjaDestinacija, decimal nosivost, List<TackaRuteModel>? tackeRute = null) =>
            PostAsync("api/nalozi", new
            {
                KlijentID = klijentId,
                Naziv = naziv,
                PolaznaDestinacija = polaznaDestinacija,
                KrajnjaDestinacija = krajnjaDestinacija,
                Nosivost = nosivost,
                TackeRute = (tackeRute ?? new List<TackaRuteModel>())
                    .Select(t => new { t.Lokacija, t.Napomena })
            });

        public Task<bool> DodeliNalogAsync(int nalogId, int korisnikId, int vozacId, string registracija) =>
            PutAsync($"api/nalozi/{nalogId}/dodela", new { KorisnikID = korisnikId, VozacID = vozacId, Registracija = registracija });

        public Task<bool> ObrisiNalogAsync(int id) => DeleteAsync($"api/nalozi/{id}");

        private static TransportniNalogViewModel MapNalogVM(NalogApiDto n) => new()
        {
            NalogID = n.NalogID,
            Naziv = n.Naziv,
            PolaznaDestinacija = n.PolaznaDestinacija,
            KrajnjaDestinacija = n.KrajnjaDestinacija,
            Nosivost = n.Nosivost,
            Klijent = n.Klijent,
            Vozac = n.Vozac ?? "-",
            Registracija = n.Registracija ?? "-",
            DatumKreiranja = n.DatumKreiranja,
            Status = n.Status,
            TackeRute = n.TackeRute.Select(t => new TackaRuteViewModel
            {
                RedniBroj = t.RedniBroj,
                Lokacija = t.Lokacija,
                Napomena = t.Napomena
            }).ToList()
        };

        // Zicani oblik odgovora api/nalozi - odgovara NalogPregledDto na strani ServisniSloj-a.
        private class NalogApiDto
        {
            public int NalogID { get; set; }
            public string Naziv { get; set; } = "";
            public string PolaznaDestinacija { get; set; } = "";
            public string KrajnjaDestinacija { get; set; } = "";
            public decimal Nosivost { get; set; }
            public string Klijent { get; set; } = "";
            public string? Vozac { get; set; }
            public string? Registracija { get; set; }
            public DateTime DatumKreiranja { get; set; }
            public string Status { get; set; } = "";
            public List<TackaRuteApiDto> TackeRute { get; set; } = new();
        }

        private class TackaRuteApiDto
        {
            public int RedniBroj { get; set; }
            public string Lokacija { get; set; } = "";
            public string? Napomena { get; set; }
        }

        // ===== HTTP helpers =====

        private async Task<bool> PostAsync(string url, object body)
        {
            var response = await _http.PostAsJsonAsync(url, body);
            if (response.IsSuccessStatusCode) { LastError = null; return true; }
            LastError = await ReadErrorAsync(response);
            return false;
        }

        private async Task<bool> PutAsync(string url, object body)
        {
            var response = await _http.PutAsJsonAsync(url, body);
            if (response.IsSuccessStatusCode) { LastError = null; return true; }
            LastError = await ReadErrorAsync(response);
            return false;
        }

        private async Task<bool> DeleteAsync(string url)
        {
            var response = await _http.DeleteAsync(url);
            if (response.IsSuccessStatusCode) { LastError = null; return true; }
            LastError = await ReadErrorAsync(response);
            return false;
        }

        // BadRequest(string) se serijalizuje kao gola JSON niska; ValidationProblem kao ProblemDetails objekat.
        private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            var text = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(text))
                return $"Greška ({(int)response.StatusCode}).";

            try
            {
                using var doc = JsonDocument.Parse(text);

                if (doc.RootElement.ValueKind == JsonValueKind.String)
                    return doc.RootElement.GetString() ?? text;

                if (doc.RootElement.TryGetProperty("errors", out var errors))
                {
                    var prva = errors.EnumerateObject().FirstOrDefault();
                    if (prva.Value.ValueKind == JsonValueKind.Array && prva.Value.GetArrayLength() > 0)
                        return prva.Value[0].GetString() ?? text;
                }

                if (doc.RootElement.TryGetProperty("title", out var title))
                    return title.GetString() ?? text;
            }
            catch (JsonException)
            {
                // Nije JSON - koristi sirov tekst odgovora.
            }

            return text;
        }
    }
}
