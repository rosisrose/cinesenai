using API_CINESENAI.Contexts;
using API_CINESENAI.DTO;
using API_CINESENAI.DTO.API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers


{

    [Route("api/[controller]")]
    [ApiController]
    public class SessoesController : Controller


    {
        private readonly CineSenaiContext _context;

        public SessoesController(CineSenaiContext context)
        {
            _context = context;
        }
       

        // GET: api/sesssões
        [HttpGet]
        public IActionResult ListarTodos()
        {
            return Ok(_context.Sessoes.ToList());
        }

        // GET: api/sessoes/{id}
        [HttpGet("{id:guid}")]
        public IActionResult BuscarPorId(Guid id)
        {
            var sessao = _context.Sessoes.Find(id);

            if (sessao == null)
                return NotFound("Sessão não encontrada.");

            return Ok(sessao);

        }
        // POST - Cadastrar sessão
        [HttpPost]
        public IActionResult Post(SessoesDTO dto)
        {
            if (dto.Inicio <= DateTime.UtcNow)
            {
                return BadRequest(
                    "A sessão deve possuir uma data futura.");
            }

            if (dto.Fim <= dto.Inicio)
            {
                return BadRequest(
                    "O horário final deve ser maior que o inicial.");
            }

            if (!_SessoesRepository.FilmeExiste(dto.FilmeId))
            {
                return BadRequest("Filme não encontrado.");
            }

            if (!_SessoesRepositoryrepository.SalaExiste(dto.SalaId))
            {
                return BadRequest("Sala não encontrada.");
            }

            if (dto.Preco != 0)
            {
                return BadRequest("A sessão deve ser gratuita.");
            }

            var sessao = new Sessoes
            {
                Id = Guid.NewGuid(),
                FilmeId = dto.FilmeId,
                SalaId = dto.SalaId,
                Inicio = dto.Inicio,
                Fim = dto.Fim,
                Preco = dto.Preco
            };

            _SessoesRepository.Cadastrar(sessao);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = sessao.Id }
               
            );
        }



        // GET: api/sessão/IDfilme/
        [HttpGet("filme/{filmeId:guid}")]
        public IActionResult BuscarPorFilme(Guid id)
        {
            var sessoes = _context.Sessoes
                .Where(s => s.FilmeId == id)
                .OrderBy(s => s.Inicio)
                 .ToList();

            return Ok(sessoes);
        }

        // GET: api/sessoes/proximo
        [HttpGet("proximas")]
        public IActionResult ProximoSessoes()
        {
            var sessoes = _context.Sessoes
                .Where(s => s.Inicio > DateTime.UtcNow == "agendado")
                .ToList();

            return Ok(sessoes);
        }



        // POST: api/sessões
        [HttpPost]
        public IActionResult Cadastrar(SessoesDTO dto)
        {
            if (dto.Inicio <= dto.DateTime.UtcNow)
                return BadRequest(" Data deve ser futura");

            if (!_context.Filmes.Any(
                       f => f.Id == dto.FilmeId))
                return BadRequest("Filme não encontrado.");

            if (!_context.Salas.Any(
                s => s.Id == dto.SalaId))
                return BadRequest("Sala não encontrada.");

            var sessao = new Sessoes
            {
                Id = Guid.NewGuid(),
                FilmeId = dto.FilmeId,
                SalaId = dto.SalaId,
                Inicio = dto.Inicio,
                 
            };

            _context.Sessoes.Add(sessao);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = sessao.Id },
                sessao
            );
        }

                
            

            // PUT: api/sessoes/id
            [HttpPut("{id:guid}")]
        public IActionResult Atualizar(
                Guid id, SessoesDTO dto)
        {
            var sessoes = _context.Sessoes.Find(id);

            if (sessoes == null)
                return NotFound(" não encontrada");

            if (dto.Inicio <= dto.Datetime.UtcNow)
                return BadRequest(" inválido");

            if (!_context.Filmes.Any(f => f.Id == dto.FilmeId))
                return BadRequest("Filme não encontrado.");

            if (!_context.Salas.Any(s => s.Id == dto.SalaId))
                return BadRequest("Sala não encontrada.");

            sessoes.Inicio = dto.Inicio;
            sessoes.FilmeId = dto.FilmeId;
            sessoes.SalaId = dto.SalaId;


            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api deleatr pelo ID
        [HttpDelete("{id:guid}")]
        public IActionResult Excluir(Guid id)
        {
            var sessoes = _context.Sessoes.Find(id);

            if (sessoes == null)
                return NotFound(" não encontrada");

       

            _context.SaveChanges();
            return NoContent();
        }
    }
}
    