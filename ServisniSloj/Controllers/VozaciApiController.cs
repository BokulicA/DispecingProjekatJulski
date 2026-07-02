using AplikacioniSloj;
using Microsoft.AspNetCore.Mvc;
using ServisniSloj.Models;
using SlojPodataka.Klase;
using System.Collections.Generic;
using System.Linq;

namespace ServisniSloj.Controllers.Api
{
    [ApiController]
    [Route("api/vozaci")]
    public class VozaciApiController : ControllerBase
    {
        private readonly VozacServis _vozacServis;

        public VozaciApiController(VozacServis vozacServis)
        {
            _vozacServis = vozacServis;
        }

        // GET: api/vozaci
        [HttpGet]
        public ActionResult<List<VozacViewModel>> GetSve()
        {
            var vozaci = _vozacServis.Prikazi().Select(v => new VozacViewModel
            {
                VozacID = v.VozacID,
                Ime = v.Ime,
                Prezime = v.Prezime,
                BrojTelefona = v.BrojTelefona
            }).ToList();

            return Ok(vozaci);
        }

        // GET: api/vozaci/{id}
        [HttpGet("{id}")]
        public ActionResult<VozacViewModel> GetPoID(int id)
        {
            var vozac = _vozacServis.PrikaziPoID(id);
            if (vozac == null)
                return NotFound();

            return Ok(new VozacViewModel
            {
                VozacID = vozac.VozacID,
                Ime = vozac.Ime,
                Prezime = vozac.Prezime,
                BrojTelefona = vozac.BrojTelefona
            });
        }

        // POST: api/vozaci
        [HttpPost]
        public ActionResult<VozacViewModel> Dodaj(NoviVozacModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var noviVozac = new Vozac
            {
                Ime = model.Ime,
                Prezime = model.Prezime,
                BrojTelefona = model.BrojTelefona
            };

            if (!_vozacServis.Dodaj(noviVozac))
                return BadRequest(_vozacServis.LastError);

            var rezultat = new VozacViewModel
            {
                VozacID = noviVozac.VozacID,
                Ime = noviVozac.Ime,
                Prezime = noviVozac.Prezime,
                BrojTelefona = noviVozac.BrojTelefona
            };

            return CreatedAtAction(nameof(GetPoID), new { id = rezultat.VozacID }, rezultat);
        }

        // PUT: api/vozaci/{id}
        [HttpPut("{id}")]
        public IActionResult Izmeni(int id, IzmeniVozacModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (id != model.VozacID)
                return BadRequest("ID u putanji i telu zahteva se ne poklapaju.");

            var izmenjeniVozac = new Vozac
            {
                VozacID = model.VozacID,
                Ime = model.Ime,
                Prezime = model.Prezime,
                BrojTelefona = model.BrojTelefona
            };

            if (!_vozacServis.Izmeni(id, izmenjeniVozac))
                return BadRequest(_vozacServis.LastError);

            return NoContent();
        }

        // DELETE: api/vozaci/{id}
        [HttpDelete("{id}")]
        public IActionResult Obrisi(int id)
        {
            if (!_vozacServis.Obrisi(id))
                return BadRequest(_vozacServis.LastError);

            return NoContent();
        }
    }
}
