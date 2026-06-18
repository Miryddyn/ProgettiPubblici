using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProgettoOfficina.DTOS;
using ProgettoOfficina.Services;

namespace ProgettoOfficina.Controllers
{
    [Route("api/interventi")]
    [ApiController]
    public class InterventoController : ControllerBase
    {
        private readonly InterventoService _service;
        public InterventoController(InterventoService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public ActionResult<IEnumerable<InterventoDTO>> ListaInterventi()
        {
            try
            {
                return Ok(_service.CercaTutti());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore interno del server: {ex.Message}");
            }
        }

        [HttpGet("{varCodice}")]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public ActionResult<InterventoDTO> CercaIntervento(string varcodice)
        {
            if (string.IsNullOrEmpty(varcodice))
            {
                return BadRequest("Il codice dell'intervento è obbligatorio.");
            }

            InterventoDTO? intDto = _service.CercaPerCodice(varcodice);
            if (intDto != null)
            {
                return Ok(intDto);
            }

            return NotFound("Intervento non trovato.");
        }

        [HttpPost]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public IActionResult InserisciIntervento(InterventoDTO intDto) {

            if (intDto.CliRif is not null &&  string.IsNullOrWhiteSpace(intDto.CliRif.cod)) { 
                return BadRequest("Il codice del cliente è obbligatorio.");
            }

            if(_service.Inserisci(intDto))
            {
                return Ok();
            }

            return BadRequest("Errore durante l'inserimento dell'intervento.");
        }

        [HttpPut("{varCodice}")]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public IActionResult AggiornaIntervento(string varCodice, InterventoDTO intervDTO)
        {
            if (string.IsNullOrWhiteSpace(varCodice) ||
                string.IsNullOrWhiteSpace(intervDTO.Targa) ||
                string.IsNullOrWhiteSpace(intervDTO.CliRif.cod))
            {
                return BadRequest();
            }
            intervDTO.Codice = varCodice;

            if (_service.Aggiorna(intervDTO))
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpDelete("{varCodice}")]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public IActionResult EliminaIntervento(string varCodice)
        {
            if (string.IsNullOrWhiteSpace(varCodice))
            {
                return BadRequest();
            }
            if (_service.Elimina(varCodice))
            {
                return Ok();
            }
            return BadRequest();
        }
    }
}
