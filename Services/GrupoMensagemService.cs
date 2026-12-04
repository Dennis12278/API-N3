using DreamApi.Data;
using DreamApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DreamApi.Services
{
    public class GrupoMensagemService
    {
        private DreamDbContext context;

        public GrupoMensagemService(DreamDbContext context)
        {
            this.context = context;
        }

        public bool EMembro(int idGrupo, int idUsuario)
        {
            return context.GruposUsuarios.Any(gu => gu.IdGrupo == idGrupo && gu.IdUsuario == idUsuario);
        }

        // últimas 100 mensagens, da mais antiga para a mais nova
        public List<MensagemGrupoDto> Listar(int idGrupo)
        {
            var mensagens = context.MensagensGrupo
                .AsNoTracking()
                .Where(m => m.IdGrupo == idGrupo)
                .OrderByDescending(m => m.DataEnvio)
                .Take(100)
                .ToList()
                .OrderBy(m => m.DataEnvio)
                .ToList();

            var idsUsuarios = mensagens.Select(m => m.IdUsuario).Distinct().ToList();

            var nomes = context.Usuarios
                .AsNoTracking()
                .Where(u => idsUsuarios.Contains(u.Id))
                .ToDictionary(u => u.Id, u => u.Nome);

            return mensagens.Select(m => new MensagemGrupoDto
            {
                Id = m.Id,
                IdUsuario = m.IdUsuario,
                NomeUsuario = nomes.ContainsKey(m.IdUsuario) ? nomes[m.IdUsuario] : "",
                Texto = m.Texto,
                DataEnvio = m.DataEnvio
            }).ToList();
        }

        public void Enviar(int idGrupo, int idUsuario, string texto)
        {
            context.MensagensGrupo.Add(new MensagemGrupo
            {
                IdGrupo = idGrupo,
                IdUsuario = idUsuario,
                Texto = texto.Trim(),
                DataEnvio = DateTime.UtcNow
            });

            context.SaveChanges();
        }
    }
}