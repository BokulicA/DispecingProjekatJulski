using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrezentacioniSloj.Models;
using PrezentacioniSloj.Services;

namespace PrezentacioniSloj.Controllers
{
    public class AdminController : Controller
    {
        private readonly BackendApiClient _backendApi;

        public AdminController(BackendApiClient backendApi)
        {
            _backendApi = backendApi;
        }

        // GET: /Admin/Index
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            return View();
        }

        // ===== KORISNICI =====

        // GET: /Admin/Korisnici
        [HttpGet]
        public async Task<IActionResult> Korisnici()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var korisnici = await _backendApi.DajSveKorisnikeAsync();

            return View(korisnici);
        }

        // GET: /Admin/NoviKorisnik
        [HttpGet]
        public IActionResult NoviKorisnik()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            return View();
        }

        // POST: /Admin/NoviKorisnik
        [HttpPost]
        public async Task<IActionResult> NoviKorisnik(NoviKorisnikModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var uspesno = await _backendApi.DodajKorisnikaAsync(model);

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Korisnik nije dodat.");
                return View(model);
            }

            TempData["Success"] = "Korisnik je uspešno dodat.";
            return RedirectToAction("Korisnici");
        }

        // GET: /Admin/IzmeniKorisnik/{id}
        [HttpGet]
        public async Task<IActionResult> IzmeniKorisnik(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var korisnik = await _backendApi.DajKorisnikaPoIDAsync(id);
            if (korisnik == null)
                return RedirectToAction("Korisnici");

            var model = new IzmeniKorisnikModel
            {
                KorisnikID = korisnik.KorisnikID,
                Ime = korisnik.Ime,
                Prezime = korisnik.Prezime,
                KorisnickoIme = korisnik.KorisnickoIme,
                TipKorisnika = korisnik.TipKorisnika
            };

            return View(model);
        }

        // POST: /Admin/IzmeniKorisnik
        [HttpPost]
        public async Task<IActionResult> IzmeniKorisnik(IzmeniKorisnikModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var postojeci = await _backendApi.DajKorisnikaPoIDAsync(model.KorisnikID);
            if (postojeci == null)
                return RedirectToAction("Korisnici");

            var uspesno = await _backendApi.IzmeniKorisnikaAsync(model);

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Korisnik nije izmenjen.");
                return View(model);
            }

            TempData["Success"] = "Korisnik je uspešno izmenjen.";
            return RedirectToAction("Korisnici");
        }

        // POST: /Admin/ObrisiKorisnik/{id}
        [HttpPost]
        public async Task<IActionResult> ObrisiKorisnik(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var uspesno = await _backendApi.ObrisiKorisnikaAsync(id);

            if (!uspesno)
                TempData["Error"] = _backendApi.LastError;
            else
                TempData["Success"] = "Korisnik je uspešno obrisan.";

            return RedirectToAction("Korisnici");
        }

        // ===== VOZACI =====

        // GET: /Admin/Vozaci
        [HttpGet]
        public async Task<IActionResult> Vozaci()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var vozaci = await _backendApi.DajSveVozaceAsync();

            return View(vozaci);
        }

        // GET: /Admin/NoviVozac
        [HttpGet]
        public IActionResult NoviVozac()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            return View();
        }

        // POST: /Admin/NoviVozac
        [HttpPost]
        public async Task<IActionResult> NoviVozac(NoviVozacModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var uspesno = await _backendApi.DodajVozacaAsync(model);

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Vozač nije dodat.");
                return View(model);
            }

            TempData["Success"] = "Vozač je uspešno dodat.";
            return RedirectToAction("Vozaci");
        }

        // GET: /Admin/IzmeniVozac/{id}
        [HttpGet]
        public async Task<IActionResult> IzmeniVozac(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var vozac = await _backendApi.DajVozacaPoIDAsync(id);
            if (vozac == null)
                return RedirectToAction("Vozaci");

            var model = new IzmeniVozacModel
            {
                VozacID = vozac.VozacID,
                Ime = vozac.Ime,
                Prezime = vozac.Prezime,
                BrojTelefona = vozac.BrojTelefona
            };

            return View(model);
        }

        // POST: /Admin/IzmeniVozac
        [HttpPost]
        public async Task<IActionResult> IzmeniVozac(IzmeniVozacModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var uspesno = await _backendApi.IzmeniVozacaAsync(model);

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Vozač nije izmenjen.");
                return View(model);
            }

            TempData["Success"] = "Vozač je uspešno izmenjen.";
            return RedirectToAction("Vozaci");
        }

        // POST: /Admin/ObrisiVozac/{id}
        [HttpPost]
        public async Task<IActionResult> ObrisiVozac(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var uspesno = await _backendApi.ObrisiVozacaAsync(id);

            if (!uspesno)
                TempData["Error"] = _backendApi.LastError;
            else
                TempData["Success"] = "Vozač je uspešno obrisan.";

            return RedirectToAction("Vozaci");
        }

        // ===== KAMIONI =====

        // GET: /Admin/Kamioni
        [HttpGet]
        public async Task<IActionResult> Kamioni()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var kamioni = await _backendApi.DajSveKamioneAsync();

            return View(kamioni);
        }

        // GET: /Admin/NoviKamion
        [HttpGet]
        public IActionResult NoviKamion()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            return View();
        }

        // POST: /Admin/NoviKamion
        [HttpPost]
        public async Task<IActionResult> NoviKamion(NoviKamionModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var uspesno = await _backendApi.DodajKamionAsync(model);

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Kamion nije dodat.");
                return View(model);
            }

            TempData["Success"] = "Kamion je uspešno dodat.";
            return RedirectToAction("Kamioni");
        }

        // GET: /Admin/IzmeniKamion/{registracija}
        [HttpGet]
        public async Task<IActionResult> IzmeniKamion(string registracija)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var kamion = await _backendApi.DajKamionPoRegistracijiAsync(registracija);
            if (kamion == null)
                return RedirectToAction("Kamioni");

            var model = new IzmeniKamionModel
            {
                Registracija = kamion.Registracija,
                Marka = kamion.Marka,
                Nosivost = kamion.Nosivost
            };

            return View(model);
        }

        // POST: /Admin/IzmeniKamion
        [HttpPost]
        public async Task<IActionResult> IzmeniKamion(IzmeniKamionModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var uspesno = await _backendApi.IzmeniKamionAsync(model);

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Kamion nije izmenjen.");
                return View(model);
            }

            TempData["Success"] = "Kamion je uspešno izmenjen.";
            return RedirectToAction("Kamioni");
        }

        // POST: /Admin/ObrisiKamion/{registracija}
        [HttpPost]
        public async Task<IActionResult> ObrisiKamion(string registracija)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var uspesno = await _backendApi.ObrisiKamionAsync(registracija);

            if (!uspesno)
                TempData["Error"] = _backendApi.LastError;
            else
                TempData["Success"] = "Kamion je uspešno obrisan.";

            return RedirectToAction("Kamioni");
        }

        // GET: /Admin/SviNalozi
        [HttpGet]
        public async Task<IActionResult> SviNalozi()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var nalozi = await _backendApi.DajSveNalogeAsync();

            return View(nalozi);
        }

        // POST: /Admin/ObrisiNalog/{id}
        [HttpPost]
        public async Task<IActionResult> ObrisiNalog(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var uspesno = await _backendApi.ObrisiNalogAsync(id);

            if (!uspesno)
                TempData["Error"] = _backendApi.LastError;
            else
                TempData["Success"] = "Nalog je uspešno obrisan.";

            return RedirectToAction("SviNalozi");
        }

        // GET: /Admin/Stampa - stampa kompletnog pregleda svih naloga
        [HttpGet]
        public async Task<IActionResult> Stampa()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            var nalozi = await _backendApi.DajSveNalogeAsync();

            ViewData["StampaNaslov"] = "Pregled svih transportnih naloga";
            return View(nalozi);
        }

        // GET: /Admin/ParametarskaStampa - forma za odabir kriterijuma stampe
        [HttpGet]
        public async Task<IActionResult> ParametarskaStampa()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            await PopuniListeZaFilter();
            return View(new StampaFilterModel());
        }

        // POST: /Admin/ParametarskaStampa - prikaz/stampa naloga po zadatim kriterijumima
        [HttpPost]
        public async Task<IActionResult> ParametarskaStampa(StampaFilterModel model)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Admin")
                return RedirectToAction("Prijava", "Nalog");

            model.Rezultati = await _backendApi.DajNalogeFiltriranoAsync(model);

            ViewData["StampaNaslov"] = "Parametarski pregled transportnih naloga";
            ViewData["StampaOpisFiltera"] = await OpisiFilter(model);

            await PopuniListeZaFilter();
            return View(model);
        }

        // Popunjava padajuce liste (klijenti, vozaci, statusi) za formu parametarske stampe.
        private async Task PopuniListeZaFilter()
        {
            ViewBag.Statusi = new List<SelectListItem>
            {
                new SelectListItem("Kreiran", "Kreiran"),
                new SelectListItem("Dodeljen", "Dodeljen")
            };

            var korisnici = await _backendApi.DajSveKorisnikeAsync();
            ViewBag.Klijenti = korisnici
                .Where(k => k.TipKorisnika == "Klijent")
                .OrderBy(k => k.Prezime)
                .Select(k => new SelectListItem($"{k.Ime} {k.Prezime}", k.KorisnikID.ToString()))
                .ToList();

            var vozaci = await _backendApi.DajSveVozaceAsync();
            ViewBag.Vozaci = vozaci
                .OrderBy(v => v.Prezime)
                .Select(v => new SelectListItem($"{v.Ime} {v.Prezime}", v.VozacID.ToString()))
                .ToList();
        }

        // Opisuje izabrane kriterijume filtera u tekstualnom obliku, za prikaz iznad rezultata.
        private async Task<string> OpisiFilter(StampaFilterModel filter)
        {
            var delovi = new List<string>();

            if (!string.IsNullOrWhiteSpace(filter.Status))
                delovi.Add($"Status: {filter.Status}");

            if (filter.KlijentID.HasValue)
            {
                var klijent = await _backendApi.DajKorisnikaPoIDAsync(filter.KlijentID.Value);
                if (klijent != null)
                    delovi.Add($"Klijent: {klijent.Ime} {klijent.Prezime}");
            }

            if (filter.VozacID.HasValue)
            {
                var vozac = await _backendApi.DajVozacaPoIDAsync(filter.VozacID.Value);
                if (vozac != null)
                    delovi.Add($"Vozač: {vozac.Ime} {vozac.Prezime}");
            }

            if (filter.DatumOd.HasValue)
                delovi.Add($"Datum od: {filter.DatumOd.Value:dd.MM.yyyy}");

            if (filter.DatumDo.HasValue)
                delovi.Add($"Datum do: {filter.DatumDo.Value:dd.MM.yyyy}");

            if (!string.IsNullOrWhiteSpace(filter.PolaznaDestinacija))
                delovi.Add($"Polazna destinacija: {filter.PolaznaDestinacija}");

            if (!string.IsNullOrWhiteSpace(filter.KrajnjaDestinacija))
                delovi.Add($"Krajnja destinacija: {filter.KrajnjaDestinacija}");

            return delovi.Count > 0 ? string.Join(" | ", delovi) : "Bez dodatnih kriterijuma (svi nalozi)";
        }
    }
}
