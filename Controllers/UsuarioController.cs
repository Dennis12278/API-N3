using System.Security.Claims;
using DreamApi.Models;
using DreamApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DreamApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : ControllerBase
    {
        private UsuarioService usuarioService;

        public UsuarioController(UsuarioService usuarioService)
        {
            this.usuarioService = usuarioService;
        }

        // GET /Usuario/Buscar?nome=ana
        [HttpGet("Buscar")]
        public IActionResult Buscar([FromQuery] string? nome)
        {
            string? texto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(texto, out int idLogado))
            {
                return Unauthorized();
            }

            List<UsuarioBuscaDto> usuarios = usuarioService.Buscar(nome, idLogado);

            return Ok(usuarios);
        }
    }
}