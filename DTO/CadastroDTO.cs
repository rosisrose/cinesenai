namespace API_CINESENAI.DTO
{
    /// <summary>Dados do cadastro público (tela de cadastro do front).</summary>
    public class CadastroDTO
    {
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
    }
}
