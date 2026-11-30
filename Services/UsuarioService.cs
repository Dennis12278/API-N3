using DreamApi.Data;
using DreamApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DreamApi.Services
{
    public class UsuarioService
    {
        private const int MaximoResultados = 20;

        private DreamDbContext context;

        public UsuarioService(DreamDbContext context)
        {
            this.context = context;
        }

        // busca por parte do nome; só devolve id, nome e avatar
        public List<UsuarioBuscaDto> Buscar(string? nome, int idLogado)
        {
            string texto = (nome ?? "").Trim();

            if (texto.Length == 0)
            {
                return new List<UsuarioBuscaDto>();
            }

            return context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id != idLogado && u.Nome.Contains(texto))
                .OrderBy(u => u.Nome)
                .Take(MaximoResultados)
                .Select(u => new UsuarioBuscaDto
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Avatar = u.Avatar
                })
                .ToList();
        }
    }
}