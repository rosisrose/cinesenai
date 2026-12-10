using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace API_CINESENAI.Controllers
{
    /// <summary>Login e cadastro público. Os dois devolvem { token, nome, cargo }.</summary>
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public AuthController(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        // POST api/auth/login
        [HttpPost("login")]
        public IActionResult Login(LoginDTO login)
        {
            Usuarios? usuario = _usuarioRepository.Autenticar(login.Email, login.Senha);

            if (usuario == null)
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." }); // 401

            return Ok(GerarResposta(usuario)); // 200
        }

        // POST api/auth/cadastro
        [HttpPost("cadastro")]
        public IActionResult Cadastro(CadastroDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
                return BadRequest(new { mensagem = "Preencha todos os campos." }); // 400

            if (_usuarioRepository.BuscarPorEmail(dto.Email) != null)
                return Conflict(new { mensagem = "E-mail já cadastrado." }); // 409

            var usuario = new Usuarios
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Cargo = "USUARIO" // todo cadastro público entra como USUARIO
            };

            _usuarioRepository.Cadastrar(usuario, dto.Senha);
            return StatusCode(201, GerarResposta(usuario)); // 201
        }

        // Monta o token (claims id e tipo) e a resposta que o front espera
        private AuthRespostaDTO GerarResposta(Usuarios usuario)
        {
            var claims = new List<Claim>
            {
                new Claim("id", usuario.Id.ToString()),
                new Claim("tipo", usuario.Cargo) // usado no [Authorize(Roles = "ADMIN")]
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Chave"]!));

            var descricao = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(10),
                SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
            };

            return new AuthRespostaDTO
            {
                Token = new JsonWebTokenHandler().CreateToken(descricao),
                Nome = usuario.Nome,
                Cargo = usuario.Cargo
            };
        }
    }
}
