namespace DreamApi.Models
{
    public class MensagemGrupo
    {
        public int Id { get; set; }
        public int IdGrupo { get; set; }
        public int IdUsuario { get; set; }
        public string Texto { get; set; } = "";
        public DateTime DataEnvio { get; set; }
    }

    public class MensagemGrupoDto
    {
        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string NomeUsuario { get; set; } = "";
        public string Texto { get; set; } = "";
        public DateTime DataEnvio { get; set; }
    }

    public class EnviarMensagemGrupoDto
    {
        public string Texto { get; set; } = "";
    }
}