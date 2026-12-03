using System.Security.Claims;
using DreamApi.Data;
using DreamApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace DreamApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DocumentoCurtidaController : ControllerBase
    {
        private readonly DreamDbContext context;

        public DocumentoCurtidaController(DreamDbContext context)
        {
            this.context = context;
        }

        // o id vem do token (quem está logado)
        private int? IdDoToken()
        {
            string? texto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(texto, out int id) ? id : null;
        }

        // quantas curtidas a publicação tem e se o usuário logado curtiu
        [HttpGet("{id:int}")]
        public IActionResult Obter(int id)
        {
            int? idUsuario = IdDoToken();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            return Ok(new CurtidaDocumentoDto
            {
                Curtiu = context.DocumentoCurtidas.Any(c => c.IdDocumento == id && c.IdUsuario == idUsuario.Value),
                Total = context.DocumentoCurtidas.Count(c => c.IdDocumento == id)
            });
        }

        // curte ou descurte (alterna)
        [HttpPost("{id:int}/Curtir")]
        public IActionResult Alternar(int id)
        {
            int? idUsuario = IdDoToken();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            var existente = context.DocumentoCurtidas
                .FirstOrDefault(c => c.IdDocumento == id && c.IdUsuario == idUsuario.Value);

            bool curtiu;

            if (existente != null)
            {
                context.DocumentoCurtidas.Remove(existente);
                curtiu = false;
            }
            else
            {
                context.DocumentoCurtidas.Add(new DocumentoCurtida
                {
                    IdDocumento = id,
                    IdUsuario = idUsuario.Value,
                    DataCurtiu = DateTime.UtcNow
                });
                curtiu = true;
            }

            context.SaveChanges();

            return Ok(new CurtidaDocumentoDto
            {
                Curtiu = curtiu,
                Total = context.DocumentoCurtidas.Count(c => c.IdDocumento == id)
            });
        }
    }
}