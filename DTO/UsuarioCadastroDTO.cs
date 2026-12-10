namespace API_CINESENAI.DTO
{
    /// <summary>Dados que o cliente envia para cadastrar ou atualizar um usuário.</summary>
    public class UsuarioCadastroDTO
    {
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!; // vai para o banco como hash
        public string Cargo { get; set; } = null!; // "ADMIN" ou "USUARIO"
    }
}
