using Microsoft.AspNetCore.Mvc;
using PrezentacioniSloj.Models;
using PrezentacioniSloj.Services;

namespace PrezentacioniSloj.Controllers
{
    public class NalogController : Controller
    {
        private readonly BackendApiClient _backendApi;

        public NalogController(BackendApiClient backendApi)
        {
            _backendApi = backendApi;
        }

        // GET: /Nalog/Prijava
        [HttpGet]
        public IActionResult Prijava()
        {
            return View();
        }

        // POST: /Nalog/Prijava
        [HttpPost]
        public async Task<IActionResult> Prijava(PrijavaModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Poziv API-ja za autentifikaciju
            var korisnik = await _backendApi.PrijaviAsync(model.KorisnickoIme, model.Lozinka);

            if (korisnik == null)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Prijava nije uspela.");
                return View(model);
            }

            // Postavljanje sesije
            HttpContext.Session.SetInt32("KorisnikID", korisnik.KorisnikID);
            HttpContext.Session.SetString("Ime", korisnik.Ime);
            HttpContext.Session.SetString("Prezime", korisnik.Prezime);
            HttpContext.Session.SetString("KorisnickoIme", korisnik.KorisnickoIme);
            HttpContext.Session.SetString("TipKorisnika", korisnik.TipKorisnika);

            // Redirekcija na osnovu tipa korisnika
            return korisnik.TipKorisnika switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Dispečer" => RedirectToAction("Index", "Dispecer"),
                "Klijent" => RedirectToAction("Index", "Klijent"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        // GET: /Nalog/Registracija
        [HttpGet]
        public IActionResult Registracija()
        {
            return View();
        }

        // POST: /Nalog/Registracija
        [HttpPost]
        public async Task<IActionResult> Registracija(RegistracijaModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Poziv API-ja za registraciju
            var uspesno = await _backendApi.RegistrujAsync(
                model.Ime,
                model.Prezime,
                model.KorisnickoIme,
                model.Lozinka,
                model.PotvrdaLozinke
            );

            if (!uspesno)
            {
                ModelState.AddModelError(string.Empty, _backendApi.LastError ?? "Registracija nije uspela.");
                return View(model);
            }

            TempData["Success"] = "Nalog je kreiran. Prijavite se.";
            return RedirectToAction("Prijava");
        }

        // GET: /Nalog/Odjava
        [HttpGet]
        public IActionResult Odjava()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Prijava");
        }
    }
}
