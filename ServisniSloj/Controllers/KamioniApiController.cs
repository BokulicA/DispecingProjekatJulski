using AplikacioniSloj;
using Microsoft.AspNetCore.Mvc;
using ServisniSloj.Models;
using SlojPodataka.Klase;
using System.Collections.Generic;
using System.Linq;

namespace ServisniSloj.Controllers.Api
{
    [ApiController]
    [Route("api/kamioni")]
    public class KamioniApiController : ControllerBase
    {
        private readonly KamionServis _kamionServis;

        public KamioniApiController(KamionServis kamionServis)
        {
            _kamionServis = kamionServis;
        }

        // GET: api/kamioni
        [HttpGet]
        public ActionResult<List<KamionViewModel>> GetSve()
        {
            var kamioni = _kamionServis.Prikazi().Select(k => new KamionViewModel
            {
                Registracija = k.Registracija,
                Marka = k.Marka,
                Nosivost = k.Nosivost
            }).ToList();

            return Ok(kamioni);
        }

        // GET: api/kamioni/{registracija}
        [HttpGet("{registracija}")]
        public ActionResult<KamionViewModel> GetPoRegistraciji(string registracija)
        {
            var kamion = _kamionServis.PrikaziPoRegistraciji(registracija);
            if (kamion == null)
                return NotFound();

            return Ok(new KamionViewModel
            {
                Registracija = kamion.Registracija,
                Marka = kamion.Marka,
                Nosivost = kamion.Nosivost
            });
        }

        // POST: api/kamioni
        [HttpPost]
        public ActionResult<KamionViewModel> Dodaj(NoviKamionModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var noviKamion = new Kamion
            {
                Registracija = model.Registracija,
                Marka = model.Marka,
                Nosivost = model.Nosivost
            };

            if (!_kamionServis.Dodaj(noviKamion))
                return BadRequest(_kamionServis.LastError);

            var rezultat = new KamionViewModel
            {
                Registracija = noviKamion.Registracija,
                Marka = noviKamion.Marka,
                Nosivost = noviKamion.Nosivost
            };

            return CreatedAtAction(nameof(GetPoRegistraciji), new { registracija = rezultat.Registracija }, rezultat);
        }

        // PUT: api/kamioni/{registracija}
        [HttpPut("{registracija}")]
        public IActionResult Izmeni(string registracija, IzmeniKamionModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (registracija != model.Registracija)
                return BadRequest("Registracija u putanji i telu zahteva se ne poklapaju.");

            var izmenjeniKamion = new Kamion
            {
                Registracija = model.Registracija,
                Marka = model.Marka,
                Nosivost = model.Nosivost
            };

            if (!_kamionServis.Izmeni(registracija, izmenjeniKamion))
                return BadRequest(_kamionServis.LastError);

            return NoContent();
        }

        // DELETE: api/kamioni/{registracija}
        [HttpDelete("{registracija}")]
        public IActionResult Obrisi(string registracija)
        {
            if (!_kamionServis.Obrisi(registracija))
                return BadRequest(_kamionServis.LastError);

            return NoContent();
        }
    }
}
