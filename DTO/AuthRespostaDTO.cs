namespace API_CINESENAI.DTO
{
    /// <summary>Resposta do login e do cadastro: o front guarda token, nome e cargo.</summary>
    public class AuthRespostaDTO
    {
        public string Token { get; set; } = null!;
        public string Nome { get; set; } = null!;
        public string Cargo { get; set; } = null!;
    }
}
