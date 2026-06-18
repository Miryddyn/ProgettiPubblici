using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProgettoOfficina.DTOS;
using ProgettoOfficina.Services;

namespace ProgettoOfficina.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterventiPerTargaController : ControllerBase
    {
        private readonly InterventoService _service;
        public InterventiPerTargaController(InterventoService service)
        {
            _service = service;
        }
        [HttpGet("{varTarga}")]
        [Authorize] // <--- PROTEGGE Controllano il JWT
        public ActionResult<IEnumerable<InterventoDTO>> ListaInterventiPerTarga(string varTarga)
        {
            try
            {
                return Ok(_service.CercaPerTarga(varTarga));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore interno del server: {ex.Message}");
            }
        }


    }
}
