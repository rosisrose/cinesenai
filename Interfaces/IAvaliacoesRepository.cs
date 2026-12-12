using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface IAvaliacoesRepository
    {
        
        
            List<Avaliacoes> Listar();

            Avaliacoes? BuscarPorId(Guid id);

            void Cadastrar(Avaliacoes avaliacoes);

            void Atualizar(Guid id, Avaliacoes avaliacoes);

            void Deletar(Guid id);
        }
 }


