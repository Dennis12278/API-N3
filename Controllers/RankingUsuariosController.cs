using DreamApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace DreamApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RankingUsuariosController : ControllerBase
    {
        private readonly DreamDbContext context;

        public RankingUsuariosController(DreamDbContext context)
        {
            this.context = context;
        }

        // usuários com mais seguidores (apenas perfis públicos)
        [HttpGet("MaisSeguidos")]
        public IActionResult MaisSeguidos([FromQuery] int limite = 10)
        {
            if (limite < 1 || limite > 50)
            {
                limite = 10;
            }

            var contagem = context.Seguidores
                .GroupBy(s => s.IdSeguido)
                .Select(g => new { IdUsuario = g.Key, Seguidores = g.Count() });

            var resultado = (from c in contagem
                             join u in context.Usuarios on c.IdUsuario equals u.Id
                             where u.PerfilPublico
                             orderby c.Seguidores descending
                             select new
                             {
                                 id = u.Id,
                                 nome = u.Nome,
                                 avatar = u.Avatar,
                                 seguidores = c.Seguidores
                             })
                            .Take(limite)
                            .ToList();

            return Ok(resultado);
        }
    }
}