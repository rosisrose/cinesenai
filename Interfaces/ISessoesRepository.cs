using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface ISessoesRepository
    {
        List<Sessoes> Listar();

        Sessoes? BuscarPorId(Guid id);

        void Cadastrar(Sessoes sessoes);

        void Atualizar(Guid id, Sessoes sessoes);

        void Deletar(Guid id);

        List<Sessoes> BuscarPorFilme(Guid id);

        List<Sessoes> ProximasSessoes();

        bool PossuiReservas(Guid id);

        bool FilmeExiste(Guid id);

        bool SalaExiste(Guid id);
    }
}
