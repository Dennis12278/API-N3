namespace DreamApi.Models
{
    // publicação com os dados do autor (nunca expõe e-mail)
    public class DocumentoDetalheDto
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public int IdTipoDocumento { get; set; }
        public string Titulo { get; set; } = "";
        public string Conteudo { get; set; } = "";
        public bool Revisado { get; set; }
        public bool Publicado { get; set; }
        public string Visibilidade { get; set; } = "";
        public DateTime? DataPublicacao { get; set; }
        public string? Capa { get; set; }
        public string? ArquivoLeitura { get; set; }
        public string? TipoArquivo { get; set; }

        public string AutorNome { get; set; } = "";
        public string? AutorAvatar { get; set; }
    }
}