using API_CINESENAI.Contexts;
using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers


{

    [Route("api/[controller]")]
    [ApiController]
    public class SessoesController : Controller


    {
        private readonly ISessoesRepository _repository;

        public SessoesController(ISessoesRepository repository)
        {
            _repository = repository;
        }


        // GET: api/sesssões
        [HttpGet]
        public IActionResult ListarTodos()
        {
            return Ok(_repository.Listar().Select(Respostas));
        }

        // GET: api/sessoes/{id}
        [HttpGet("{id:guid}")]
        public IActionResult BuscarPorId(Guid id)
        {
            var sessao = _repository.BuscarPorId(id);

            if (sessao == null)
                return NotFound("Sessão não encontrada.");

            return Ok(sessao);

        }

        // GET - Buscar sessões por filme
        [HttpGet("filme/{filmeId:guid}")]
        public IActionResult BuscarPorFilme(Guid filmeId)
        {
            return Ok(_repository
                .BuscarPorFilme(filmeId)
                .Select(Respostas));
        }

        // GET - Próximas sessões
        [HttpGet("proximas")]
        public IActionResult ProximasSessoes()
        {
            return Ok(_repository
                .ProximasSessoes()
                .Select(Respostas));

        }

        // POST - Cadastrar sessão
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public IActionResult Cadastrar(SessoesDTO dto)
        {
            if (dto.Inicio <= DateTime.UtcNow)
            {
                return BadRequest("A sessão deve possuir uma data futura.");
            }

            if (dto.Fim <= dto.Inicio)
            {
                return BadRequest("O horário final deve ser maior que o inicial.");
            }

            if (!_repository.FilmeExiste(dto.FilmeId))
            {
                return BadRequest("Filme não encontrado.");
            }

            if (!_repository.SalaExiste(dto.SalaId))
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
                Preco = 0
            };

            _repository.Cadastrar(sessao);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = sessao.Id },
                Respostas(sessao)

            );
        }



        [HttpPut("{id:guid}")]
        [Authorize(Roles = "ADMIN")]
        public IActionResult Atualizar(Guid id, SessoesDTO dto)
        {
            if (_repository.BuscarPorId(id) == null)
            {
                return NotFound("Sessão não encontrada.");
            }

            if (_repository.PossuiReservas(id))
            {
                return Conflict("A sessão possui reservas.");
            }

            if (dto.Inicio <= DateTime.UtcNow)
            {
                return BadRequest("Data inicial inválida.");
            }

            if (dto.Fim <= dto.Inicio)
            {
                return BadRequest("Horário final inválido.");
            }

            if (!_repository.FilmeExiste(dto.FilmeId))
            {
                return BadRequest("Filme não encontrado.");
            }

            if (!_repository.SalaExiste(dto.SalaId))
            {
                return BadRequest("Sala não encontrada.");
            }

            if (dto.Preco != 0)
            {
                return BadRequest("A sessão deve ser gratuita.");
            }

            var sessao = new Sessoes
            {
                FilmeId = dto.FilmeId,
                SalaId = dto.SalaId,
                Inicio = dto.Inicio,
                Fim = dto.Fim,
                Preco = 0
            };

            _repository.Atualizar(id, sessao);

            return NoContent();
        }

        // DELETE: api deleatr pelo ID
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "ADMIN")]
        public IActionResult Excluir(Guid id)
        {
            if (_repository.BuscarPorId(id) == null)
                return NotFound("Sessão não encontrada.");

            if (_repository.PossuiReservas(id))
                return Conflict("A sessão possui reservas.");

            _repository.Deletar(id);

            return NoContent();
        }




        private static object Respostas(Sessoes sessao)
        {
            return new
            {
                sessao.Id,
                sessao.FilmeId,
                sessao.SalaId,
                sessao.Inicio,
                sessao.Fim,
                sessao.Preco
            };
        } } }

    




    