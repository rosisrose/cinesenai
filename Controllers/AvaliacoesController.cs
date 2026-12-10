using API_CINESENAI.Contexts;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvaliacoesController : ControllerBase
    {
        private readonly CineSenaiContext _context;

        public AvaliacoesController(CineSenaiContext context)
        {
            _context = context;
        }

        // GET: api/avaliacoes
        [HttpGet]
        public IActionResult ListarTodos()
        {
            return Ok(_context.Avaliacoes.ToList());
        }

        // GET: api/avaliacoes/{id}
        [HttpGet("{id:guid}")]
        public IActionResult BuscarPorId(Guid id)
        {
            var avaliacao = _context.Avaliacoes.Find(id);

            if (avaliacao == null)
                return NotFound();

            return Ok(avaliacao);
        }

        // GET: api/avaliacoes/filme/{filmeId}
        [HttpGet("filme/{filmeId:guid}")]
        public IActionResult BuscarPorFilme(Guid filmeId)
        {
            var avaliacoes = _context.Avaliacoes
                .Where(a => a.FilmeId == filmeId)
                .ToList();

            return Ok(avaliacoes);
        }

        // GET: api/avaliacoes/usuario/{usuarioId}
        [HttpGet("usuario/{usuarioId:guid}")]
        public IActionResult BuscarPorUsuario(Guid usuarioId)
        {
            var avaliacoes = _context.Avaliacoes
                .Where(a => a.UsuarioId == usuarioId)
                .ToList();

            return Ok(avaliacoes);
        }

        // GET: api/avaliacoes/filme/{filmeId}/media
        [HttpGet("filme/{filmeId:guid}/media")]
        public IActionResult CalcularMedia(Guid filmeId)
        {
            var notas = _context.Avaliacoes
                .Where(a => a.FilmeId == filmeId)
                .Select(a => (double)a.Nota)
                .ToList();

            if (notas.Count == 0)
                return NotFound("Filme sem avaliações");

            return Ok(new
            {
                media = notas.Average(),
                quantidade = notas.Count
            });
        }

        // POST: api/avaliacoes
        [HttpPost]
        public IActionResult Cadastrar(AvaliacaoDTO dto)
        {
            if (dto.Nota < 1 || dto.Nota > 5)
                return BadRequest("A nota deve ser entre 1 e 5");

            var avaliacao = new Avaliacoes
            {
                Id = Guid.NewGuid(),
                UsuarioId = dto.UsuarioId,
                FilmeId = dto.FilmeId,
                Nota = dto.Nota,
                Comentario = dto.Comentario,
                CriadoEm = DateTime.UtcNow
            };

            _context.Avaliacoes.Add(avaliacao);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = avaliacao.Id },
                avaliacao
            );
        }

        // PUT: api/avaliacoes/{id}
        [HttpPut("{id:guid}")]
        public IActionResult Atualizar(
            Guid id, AvaliacaoDTO dto)
        {
            var avaliacao = _context.Avaliacoes.Find(id);

            if (avaliacao == null)
                return NotFound();

            if (dto.Nota < 1 || dto.Nota > 5)
                return BadRequest("Nota inválida");

            avaliacao.Nota = dto.Nota;
            avaliacao.Comentario = dto.Comentario;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/avaliacoes/{id}
        [HttpDelete("{id:guid}")]
        public IActionResult Excluir(Guid id)
        {
            var avaliacao = _context.Avaliacoes.Find(id);

            if (avaliacao == null)
                return NotFound();

            _context.Avaliacoes.Remove(avaliacao);
            _context.SaveChanges();

            return NoContent();
        }
    }

    public class AvaliacaoDTO
    {
        public Guid UsuarioId { get; set; }
        public Guid FilmeId { get; set; }
        public byte Nota { get; set; }
        public string? Comentario { get; set; }
    }
}
