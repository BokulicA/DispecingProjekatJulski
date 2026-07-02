using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrezentacioniSloj.Models;
using PrezentacioniSloj.Services;

namespace PrezentacioniSloj.Controllers
{
    public class DispecerController : Controller
    {
        private readonly BackendApiClient _backendApi;

        public DispecerController(BackendApiClient backendApi)
        {
            _backendApi = backendApi;
        }

        // GET: /Dispecer/Index
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            return View();
        }

        // GET: /Dispecer/KreiraniNalozi
        public async Task<IActionResult> KreiraniNalozi()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            var nalozi = await _backendApi.DajKreiraneNalogeAsync();

            return View(nalozi);
        }

        // GET: /Dispecer/DodeliNalog/5
        [HttpGet]
        public async Task<IActionResult> DodeliNalog(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            ViewBag.NalogID = id;
            ViewBag.Vozaci = await _backendApi.DajSveVozaceAsync();
            ViewBag.Kamioni = await _backendApi.DajSveKamioneAsync();

            return View();
        }

        // POST: /Dispecer/DodeliNalog
        [HttpPost]
        public async Task<IActionResult> DodeliNalog(DodeliNalogModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.NalogID = model.NalogID;
                ViewBag.Vozaci = await _backendApi.DajSveVozaceAsync();
                ViewBag.Kamioni = await _backendApi.DajSveKamioneAsync();
                return View(model);
            }

            var korisnikId = HttpContext.Session.GetInt32("KorisnikID");
            if (korisnikId == null)
                return RedirectToAction("Prijava", "Nalog");

            var uspesno = await _backendApi.DodeliNalogAsync(
                model.NalogID,
                korisnikId.Value,
                model.VozacID,
                model.Registracija
            );

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Nalog nije dodeljen.");
                ViewBag.NalogID = model.NalogID;
                ViewBag.Vozaci = await _backendApi.DajSveVozaceAsync();
                ViewBag.Kamioni = await _backendApi.DajSveKamioneAsync();
                return View(model);
            }

            TempData["Success"] = "Nalog je uspešno dodeljen.";
            return RedirectToAction("KreiraniNalozi");
        }

        // GET: /Dispecer/SviNalozi
        [HttpGet]
        public async Task<IActionResult> SviNalozi()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            var nalozi = await _backendApi.DajSveNalogeAsync();

            return View(nalozi);
        }

        // GET: /Dispecer/Detalji/5 - master (nalog) + detalj (tacke rute) prikaz
        [HttpGet]
        public async Task<IActionResult> Detalji(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            var nalog = await _backendApi.DajNalogPoIDAsync(id);
            if (nalog == null)
                return NotFound();

            return View(nalog);
        }

        // GET: /Dispecer/Stampa
        [HttpGet]
        public async Task<IActionResult> Stampa()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            var nalozi = await _backendApi.DajSveNalogeAsync();

            ViewData["StampaNaslov"] = "Pregled svih transportnih naloga";
            return View(nalozi);
        }

        // GET: /Dispecer/ParametarskaStampa
        [HttpGet]
        public async Task<IActionResult> ParametarskaStampa()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            await PopuniListeZaFilter();
            return View(new StampaFilterModel());
        }

        // POST: /Dispecer/ParametarskaStampa
        [HttpPost]
        public async Task<IActionResult> ParametarskaStampa(StampaFilterModel model)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Dispečer")
                return RedirectToAction("Prijava", "Nalog");

            model.Rezultati = await _backendApi.DajNalogeFiltriranoAsync(model);

            ViewData["StampaNaslov"] = "Parametarski pregled transportnih naloga";
            ViewData["StampaOpisFiltera"] = await OpisiFilter(model);

            await PopuniListeZaFilter();
            return View(model);
        }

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
