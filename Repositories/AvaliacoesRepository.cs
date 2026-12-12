using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    public class AvaliacoesRepository : IAvaliacoesRepository
    {
        
           
            private readonly CineSenaiContext _context;

            public AvaliacoesRepository(
                CineSenaiContext context)
            {
                _context = context;
            }

            // GET - Listar todas as avaliações
            public List<Avaliacoes> Listar()
            {
                return _context.Avaliacoes.ToList();
            }

            // GET - Buscar por ID
            public Avaliacoes? BuscarPorId(Guid id)
            {
                return _context.Avaliacoes.Find(id);
            }

            // POST - Cadastrar
            public void Cadastrar(Avaliacoes avaliacao)
            {
                _context.Avaliacoes.Add(avaliacao);
                _context.SaveChanges();
            }

            // PUT - Atualizar
            public void Atualizar(
                Guid id, Avaliacoes avaliacoes)
            {
                var avaliacaoBuscada =
                    _context.Avaliacoes.Find(id);

                if (avaliacaoBuscada != null)
                {
                    avaliacaoBuscada.Nota =
                        avaliacoes.Nota;

                    avaliacaoBuscada.Comentario =
                        avaliacoes.Comentario;

                    _context.SaveChanges();
                }
            }

            // DELETE - Excluir
            public void Deletar(Guid id)
            {
                var avaliacaoBuscada =
                    _context.Avaliacoes.Find(id);

                if (avaliacaoBuscada != null)
                {
                    _context.Avaliacoes.Remove(
                        avaliacaoBuscada);

                    _context.SaveChanges();
                }
            }
        }
    }

