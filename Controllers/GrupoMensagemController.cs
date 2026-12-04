using System.Security.Claims;
using DreamApi.Models;
using DreamApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DreamApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GrupoMensagemController : ControllerBase
    {
        private GrupoMensagemService service;

        public GrupoMensagemController(GrupoMensagemService service)
        {
            this.service = service;
        }

        // o id vem do token (quem está logado)
        private int? IdDoToken()
        {
            string? texto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(texto, out int id) ? id : null;
        }

        [HttpGet("{id:int}/Mensagens")]
        public IActionResult Listar(int id)
        {
            int? idUsuario = IdDoToken();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            return Ok(service.Listar(id));
        }

        [HttpPost("{id:int}/Mensagens")]
        public IActionResult Enviar(int id, [FromBody] EnviarMensagemGrupoDto dto)
        {
            int? idUsuario = IdDoToken();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(dto.Texto))
            {
                return BadRequest("Escreva uma mensagem.");
            }

            // só quem segue o grupo participa da conversa
            if (!service.EMembro(id, idUsuario.Value))
            {
                return StatusCode(403, "Siga o grupo para participar da conversa.");
            }

            service.Enviar(id, idUsuario.Value, dto.Texto);

            return Ok();
        }
    }
}