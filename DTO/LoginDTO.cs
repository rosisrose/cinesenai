namespace API_CINESENAI.DTO
{
    /// <summary>Dados enviados no login.</summary>
    public class LoginDTO
    {
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
    }
}
