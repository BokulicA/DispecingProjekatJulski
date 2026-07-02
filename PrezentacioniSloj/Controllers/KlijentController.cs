using Microsoft.AspNetCore.Mvc;
using PrezentacioniSloj.Models;
using PrezentacioniSloj.Services;

namespace PrezentacioniSloj.Controllers
{
    public class KlijentController : Controller
    {
        private readonly BackendApiClient _backendApi;

        public KlijentController(BackendApiClient backendApi)
        {
            _backendApi = backendApi;
        }

        // GET: /Klijent/Index
        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Klijent")
                return RedirectToAction("Prijava", "Nalog");

            return View();
        }

        // GET: /Klijent/MojiNalozi
        [HttpGet]
        public async Task<IActionResult> MojiNalozi()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Klijent")
                return RedirectToAction("Prijava", "Nalog");

            var korisnikId = HttpContext.Session.GetInt32("KorisnikID");
            if (korisnikId == null)
                return RedirectToAction("Prijava", "Nalog");

            var nalozi = await _backendApi.DajNalogePoKlijentuAsync(korisnikId.Value);

            return View(nalozi);
        }

        // GET: /Klijent/NoviNalog
        [HttpGet]
        public IActionResult NoviNalog()
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Klijent")
                return RedirectToAction("Prijava", "Nalog");

            return View();
        }

        // POST: /Klijent/NoviNalog
        [HttpPost]
        public async Task<IActionResult> NoviNalog(NoviNalogModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var korisnikId = HttpContext.Session.GetInt32("KorisnikID");
            if (korisnikId == null)
                return RedirectToAction("Prijava", "Nalog");

            var uspesno = await _backendApi.DodajNalogAsync(
                korisnikId.Value,
                model.Naziv,
                model.PolaznaDestinacija,
                model.KrajnjaDestinacija,
                model.Nosivost,
                model.TackeRute
            );

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Nalog nije kreiran.");
                return View(model);
            }

            TempData["Success"] = "Nalog je uspešno kreiran.";
            return RedirectToAction("MojiNalozi");
        }

        // GET: /Klijent/Detalji/5 - master (nalog) + detalj (tacke rute) prikaz
        [HttpGet]
        public async Task<IActionResult> Detalji(int id)
        {
            if (HttpContext.Session.GetString("TipKorisnika") != "Klijent")
                return RedirectToAction("Prijava", "Nalog");

            var nalog = await _backendApi.DajNalogPoIDAsync(id);
            if (nalog == null)
                return NotFound();

            return View(nalog);
        }
    }
}
