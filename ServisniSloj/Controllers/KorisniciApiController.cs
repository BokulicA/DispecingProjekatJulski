using AplikacioniSloj;
using Microsoft.AspNetCore.Mvc;
using ServisniSloj.Models;
using ServisniSloj.Models.Api;
using SlojPodataka.Klase;
using System.Collections.Generic;
using System.Linq;

namespace ServisniSloj.Controllers.Api
{
    [ApiController]
    [Route("api/korisnici")]
    public class KorisniciApiController : ControllerBase
    {
        private readonly KorisnikServis _korisnikServis;

        public KorisniciApiController(KorisnikServis korisnikServis)
        {
            _korisnikServis = korisnikServis;
        }

        private static KorisnikViewModel MapVM(Korisnik k) => new KorisnikViewModel
        {
            KorisnikID = k.KorisnikID,
            Ime = k.Ime,
            Prezime = k.Prezime,
            KorisnickoIme = k.KorisnickoIme,
            TipKorisnika = k.TipKorisnika
        };

        // GET: api/korisnici
        [HttpGet]
        public ActionResult<List<KorisnikViewModel>> GetSve()
        {
            return Ok(_korisnikServis.Prikazi().Select(MapVM).ToList());
        }

        // GET: api/korisnici/{id}
        [HttpGet("{id}")]
        public ActionResult<KorisnikViewModel> GetPoID(int id)
        {
            var korisnik = _korisnikServis.PrikaziPoID(id);
            if (korisnik == null)
                return NotFound();

            return Ok(MapVM(korisnik));
        }

        // POST: api/korisnici
        [HttpPost]
        public ActionResult<KorisnikViewModel> Dodaj(NoviKorisnikModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            Korisnik noviKorisnik = model.TipKorisnika switch
            {
                "Admin" => new Administrator(),
                "Dispečer" => new Dispecer(),
                _ => new Klijent()
            };

            noviKorisnik.Ime = model.Ime;
            noviKorisnik.Prezime = model.Prezime;
            noviKorisnik.KorisnickoIme = model.KorisnickoIme;
            noviKorisnik.Lozinka = model.Lozinka;
            noviKorisnik.TipKorisnika = model.TipKorisnika;

            if (!_korisnikServis.Dodaj(noviKorisnik))
                return BadRequest(_korisnikServis.LastError);

            return CreatedAtAction(nameof(GetPoID), new { id = noviKorisnik.KorisnikID }, MapVM(noviKorisnik));
        }

        // PUT: api/korisnici/{id}
        // Menja Ime/Prezime/KorisnickoIme; lozinka i tip korisnika se ne diraju ovim putem.
        [HttpPut("{id}")]
        public IActionResult Izmeni(int id, IzmeniKorisnikModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (id != model.KorisnikID)
                return BadRequest("ID u putanji i telu zahteva se ne poklapaju.");

            var postojeci = _korisnikServis.PrikaziPoID(id);
            if (postojeci == null)
                return NotFound();

            Korisnik izmenjeniKorisnik = postojeci.TipKorisnika switch
            {
                "Admin" => new Administrator(),
                "Dispečer" => new Dispecer(),
                _ => new Klijent()
            };

            izmenjeniKorisnik.Ime = model.Ime;
            izmenjeniKorisnik.Prezime = model.Prezime;
            izmenjeniKorisnik.KorisnickoIme = model.KorisnickoIme;
            izmenjeniKorisnik.Lozinka = postojeci.Lozinka;
            izmenjeniKorisnik.TipKorisnika = postojeci.TipKorisnika;

            if (!_korisnikServis.Izmeni(id, izmenjeniKorisnik))
                return BadRequest(_korisnikServis.LastError);

            return NoContent();
        }

        // DELETE: api/korisnici/{id}
        [HttpDelete("{id}")]
        public IActionResult Obrisi(int id)
        {
            if (!_korisnikServis.Obrisi(id))
                return BadRequest(_korisnikServis.LastError);

            return NoContent();
        }

        // POST: api/korisnici/prijava
        [HttpPost("prijava")]
        public ActionResult<KorisnikViewModel> Prijava(PrijavaApiRequest model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var korisnik = _korisnikServis.Prijavi(model.KorisnickoIme, model.Lozinka);
            if (korisnik == null)
                return BadRequest(_korisnikServis.LastError);

            return Ok(MapVM(korisnik));
        }

        // POST: api/korisnici/registracija
        [HttpPost("registracija")]
        public IActionResult Registracija(RegistracijaApiRequest model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var uspesno = _korisnikServis.Registruj(
                model.Ime,
                model.Prezime,
                model.KorisnickoIme,
                model.Lozinka,
                model.PotvrdaLozinke
            );

            if (!uspesno)
                return BadRequest(_korisnikServis.LastError);

            return NoContent();
        }
    }
}
