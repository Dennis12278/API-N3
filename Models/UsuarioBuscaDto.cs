namespace DreamApi.Models
{
    // resultado da busca de usuários: só o necessário para listar
    public class UsuarioBuscaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string? Avatar { get; set; }
    }
}