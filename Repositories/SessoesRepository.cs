using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    public class SessoesRepository :ISessoesRepository
    {
        private readonly CineSenaiContext _context;

            public SessoesRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // listar a sessoes
        public List<Sessoes> Listar()
        {
            return _context.Sessoes
                .OrderBy(s => s.Inicio)
                .ToList();
        }

        // Buscar sessão por ID
        public Sessoes? BuscarPorId(Guid id)
        {
            return _context.Sessoes.Find(id);
        }

        // Cadastrar sessão
        public void Cadastrar(Sessoes sessao)
        {
            _context.Sessoes.Add(sessao);
            _context.SaveChanges();
        }
        // Atualizar sessão
        public void Atualizar(Guid id, Sessoes sessao)
        {
            var sessaoBuscada = _context.Sessoes.Find(id);

            if (sessaoBuscada != null)
            {
                sessaoBuscada.FilmeId = sessao.FilmeId;

                sessaoBuscada.SalaId = sessao.SalaId;

                sessaoBuscada.Inicio = sessao.Inicio;
                sessaoBuscada.Fim = sessao.Fim;
                sessaoBuscada.Preco = sessao.Preco;

                _context.SaveChanges();
            }
        }

        // Cancelar sessão
        public void Deletar(Guid id)
        {
            var sessaoBuscada = _context.Sessoes.Find(id);

            if (sessaoBuscada != null)
            {
                _context.Sessoes.Remove(sessaoBuscada);

                _context.SaveChanges();
            }
        }

        // Buscar sessões de um determinado filme
        public List<Sessoes> BuscarPorFilme(Guid id)
        {
            return _context.Sessoes
                .Where(s => s.FilmeId == id)
                .OrderBy(s => s.Inicio)
                .ToList();
        }

        // Listar próximas sessões
        public List<Sessoes> ProximasSessoes()
        {
            return _context.Sessoes
                .Where(s => s.Inicio > DateTime.UtcNow)
                   
                .OrderBy(s => s.Inicio)
                .ToList();
        }
        // Verificar se existem reservas
        public bool PossuiReservas(Guid id)
        {
            return _context.Sessoes
                .Any(s => s.Id == id && s.Reservas.Any());
        }

        // Verificar se o filme existe
        public bool FilmeExiste(Guid id)
        {
            return _context.Filmes.Any(f => f.Id == id);
        }

        // Verificar se a sala existe
        public bool SalaExiste(Guid id)
        {
            return _context.Salas.Any(s => s.Id == id);
        }
    }
}

       

