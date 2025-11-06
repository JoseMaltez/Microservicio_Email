using Microsoft.AspNetCore.Mvc;
using Microservicio_Email.Models;
using Microservicio_Email.Services;

namespace Microservicio_Email.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly EmailSender _emailSender;

        public EmailController(EmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequest request)
        {
            if (string.IsNullOrEmpty(request.To) || string.IsNullOrEmpty(request.Subject) || string.IsNullOrEmpty(request.Body))
                return BadRequest("Faltan datos.");

            await _emailSender.SendEmailAsync(request.To, request.Subject, request.Body);
            return Ok("Correo enviado exitosamente.");
        }
    }
}
