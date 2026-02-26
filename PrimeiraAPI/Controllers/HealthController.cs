using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PrimeiraAPI.Controllers
{
    [Route("api/statosAPI")] // Rota base:/api/health
    [ApiController] // ativa validações automáticas e outras funcionalidades de API

   
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            // Retorna um status 200 OK com uma mensagem de saúde
            return Ok(new
            {
                status = "up", service = "Primeira API",
                date =DateTime.Now

            });
        }
    }
}
