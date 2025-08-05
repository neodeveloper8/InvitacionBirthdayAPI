using InvitacionBirthdayAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvitacionBirthdayAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RSVPController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RSVPController> _logger;

        public RSVPController(ApplicationDbContext context, ILogger<RSVPController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitRSVP([FromBody] RSVPRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Obtener la IP del cliente
                var clientIP = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                // Verificar si ya existe una respuesta de este nombre (opcional)
                var existingRSVP = await _context.InvitacionRSVP
                    .FirstOrDefaultAsync(r => r.Nombre.ToLower() == request.Nombre.ToLower());

                if (existingRSVP != null)
                {
                    // Actualizar respuesta existente
                    existingRSVP.Respuesta = request.Respuesta;
                    existingRSVP.FechaRespuesta = DateTime.Now;
                    existingRSVP.IP = clientIP;

                    _context.InvitacionRSVP.Update(existingRSVP);
                    _logger.LogInformation($"RSVP actualizado para {request.Nombre}: {request.Respuesta}");
                }
                else
                {
                    // Crear nueva respuesta
                    var rsvp = new InvitacionRSVP
                    {
                        Nombre = request.Nombre.Trim(),
                        Respuesta = request.Respuesta,
                        FechaRespuesta = DateTime.Now,
                        IP = clientIP
                    };

                    _context.InvitacionRSVP.Add(rsvp);
                    _logger.LogInformation($"Nuevo RSVP creado para {request.Nombre}: {request.Respuesta}");
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = request.Respuesta == "SI" ?
                        $"¡Genial {request.Nombre}! Te esperamos en la fiesta 🎉" :
                        $"Gracias por responder {request.Nombre}. ¡Te extrañaremos! 😢"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar RSVP");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error interno del servidor"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRSVPs()
        {
            try
            {
                var rsvps = await _context.InvitacionRSVP
                    .OrderByDescending(r => r.FechaRespuesta)
                    .Select(r => new {
                        r.Id,
                        r.Nombre,
                        r.Respuesta,
                        r.FechaRespuesta
                    })
                    .ToListAsync();

                var stats = new
                {
                    TotalRespuestas = rsvps.Count,
                    Confirmados = rsvps.Count(r => r.Respuesta == "SI"),
                    NoVienen = rsvps.Count(r => r.Respuesta == "NO"),
                    Respuestas = rsvps
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener RSVPs");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
    }
}
