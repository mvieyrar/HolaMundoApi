using HolaMundoApi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace HolaMundoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaludosController : ControllerBase
    {
        [HttpPost]
        public IActionResult Saludar([FromBody] MensajeDto mensaje)
        {
            //return View();
            //return Ok(new { Respuesta = $"Hola! Has enviado el mensaje: {mensaje}" });
            IdDto id = new IdDto {Fecha=DateTime.Now, Saludo = mensaje.Saludo };
            return Ok(id);
        }

        [HttpDelete]
        public IActionResult HacerError()
        {
            ProblemDetails problemDetails;
            problemDetails = new ProblemDetails
            {
                Title = "Error al borrar los saludos",
                Detail = "Ocurrió un error.",
                Status = 500,
                Instance = HttpContext.Request.Path
            };
            //return Ok(new { Respuesta = "Saludos borrados" });
            return StatusCode(500, problemDetails);
        }
    }
}
