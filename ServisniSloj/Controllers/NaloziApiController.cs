using AplikacioniSloj;
using Microsoft.AspNetCore.Mvc;
using ServisniSloj.Models.Api;
using SlojPodataka.Klase;
using System.Collections.Generic;
using System.Linq;

namespace ServisniSloj.Controllers.Api
{
    [ApiController]
    [Route("api/nalozi")]
    public class NaloziApiController : ControllerBase
    {
        private readonly TransportniNalogServis _nalogServis;

        public NaloziApiController(TransportniNalogServis nalogServis)
        {
            _nalogServis = nalogServis;
        }

        // GET: api/nalozi
        // GET: api/nalozi?status=Kreiran&klijentID=3&vozacID=2&datumOd=2026-01-01&datumDo=2026-06-01
        [HttpGet]
        public ActionResult<List<NalogPregledDto>> GetSve([FromQuery] NalogFilter filter)
        {
            return Ok(_nalogServis.PrikaziFiltrirano(filter));
        }

        // GET: api/nalozi/{id}
        [HttpGet("{id}")]
        public ActionResult<NalogPregledDto> GetPoID(int id)
        {
            var nalog = _nalogServis.PrikaziPoID(id);
            if (nalog == null)
                return NotFound();

            return Ok(nalog);
        }

        // POST: api/nalozi
        [HttpPost]
        public ActionResult<NalogPregledDto> Dodaj(NoviNalogApiRequest model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var uspesno = _nalogServis.Dodaj(
                model.KlijentID,
                model.Naziv,
                model.PolaznaDestinacija,
                model.KrajnjaDestinacija,
                model.Nosivost,
                model.TackeRute?.Select(t => (t.Lokacija, t.Napomena)).ToList()
            );

            if (!uspesno)
                return BadRequest(_nalogServis.LastError);

            var noviNalog = _nalogServis.PrikaziPoKlijentu(model.KlijentID)
                .OrderByDescending(n => n.NalogID)
                .First();

            return CreatedAtAction(nameof(GetPoID), new { id = noviNalog.NalogID }, noviNalog);
        }

        // PUT: api/nalozi/{id}/dodela
        [HttpPut("{id}/dodela")]
        public ActionResult<NalogPregledDto> Dodeli(int id, DodeliNalogApiRequest model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var uspesno = _nalogServis.Dodeli(id, model.KorisnikID, model.VozacID, model.Registracija);

            if (!uspesno)
                return BadRequest(_nalogServis.LastError);

            return Ok(_nalogServis.PrikaziPoID(id));
        }

        // DELETE: api/nalozi/{id}
        [HttpDelete("{id}")]
        public IActionResult Obrisi(int id)
        {
            if (!_nalogServis.Obrisi(id))
                return BadRequest(_nalogServis.LastError);

            return NoContent();
        }
    }
}
