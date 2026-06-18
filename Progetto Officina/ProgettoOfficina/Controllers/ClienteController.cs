using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProgettoOfficina.DTOS;
using ProgettoOfficina.Services;

namespace ProgettoOfficina.Controllers
{
    [Route("api/clienti")]//http://localhost:****/api/clienti
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService _service;
        public ClienteController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public ActionResult<IEnumerable<ClienteDTO>> ListaClienti()
        {
            return Ok(_service.CercaTutti());
        }//Lista Clienti

        [HttpGet("{varCodice}")]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public ActionResult<ClienteDTO?> VisualizzaCliente(string varCodice)
        {
            if (string.IsNullOrWhiteSpace(varCodice))
            {
                return BadRequest("Il codice cliente non può essere vuoto.");
            }

            ClienteDTO? risultato = _service.CercaPerCodice(varCodice);
            if (risultato is not null)
            {
                return Ok(risultato);
            }
            return NotFound($"Cliente con codice '{varCodice}' non trovato.");
        }// VisualizzaCliente 

        [HttpPost]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public IActionResult InserisciCliente(ClienteDTO cliDto)
        {
            if (_service.Inserisci(cliDto))
            {
                return Ok();
            }
            return BadRequest("Impossibile inserire il cliente. Verifica i dati e riprova.");
        }

        [HttpPut("{varcodice}")]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public IActionResult AggiornaCliente(string varCodice, ClienteDTO cliDTO)
        {
            if (string.IsNullOrWhiteSpace(varCodice) ||
                string.IsNullOrWhiteSpace(cliDTO.nom) ||
                string.IsNullOrWhiteSpace(cliDTO.cog))
            {
                return BadRequest();
            }
            cliDTO.cod = varCodice;

            if (_service.Aggiorna(cliDTO))
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpDelete("{varCodice}")]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public IActionResult EliminaCliente(string varCodice)
        {
            if (string.IsNullOrWhiteSpace(varCodice)){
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