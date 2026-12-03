namespace DreamApi.Models
{
    public class DocumentoCurtida
    {
        public int Id { get; set; }
        public int IdDocumento { get; set; }
        public int IdUsuario { get; set; }
        public DateTime DataCurtiu { get; set; }
    }

    public class CurtidaDocumentoDto
    {
        public bool Curtiu { get; set; }
        public int Total { get; set; }
    }
}