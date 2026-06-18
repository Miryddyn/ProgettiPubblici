using Microsoft.AspNetCore.Mvc;
using ProgettoOfficina.Filters;

namespace ProgettoOfficina.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProfiloController : Controller
    {
        [HttpGet("profilo-amministratore")]
        [AutorizzaUtentePerTipo("ADMIN")]       //Verifico il JWT che sia admin
        public IActionResult ProfiloAmministratore()
        {
            return Ok(new
            {
                Status = "SUCCESS",
                Data = "Accesso con profilo amministratore",
                TipoUtente = "ADMIN"
            });
        }

        [HttpGet("profilo-utente")]
        [AutorizzaUtentePerTipo("USER")]        //Verifico il JWT che sia Utente
        public IActionResult ProfiloUtente()
        {
            return Ok(new
            {
                Status ="SUCCESS",
                Data= "Accesso con profilo utente"
            });
        }

        [HttpGet("profilo-cliente")]
        [AutorizzaUtentePerTipo("CUSTOMER")]    //Verifico il JWT che sia cliente
        public IActionResult ProfiloCliente()
        {
            return Ok(new
            {
                Status = "SUCCESS",
                Data = "Accesso con profilo cliente"
            });
        }
    }
}
