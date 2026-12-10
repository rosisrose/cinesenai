using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface IAvaliacoesRepository
    {
        
        
            List<Avaliacoes> Listar();

            Avaliacoes? BuscarPorId(int id);

            void Cadastrar(Avaliacoes avaliacoes);

            void Atualizar(int id, Avaliacoes avaliacoes);

            void Deletar(int id);
        }
 }


