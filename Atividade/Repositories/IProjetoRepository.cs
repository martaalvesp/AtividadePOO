using Atividade.Models;

namespace Atividade.Repositories
{
    public interface IProjetoRepository
    {

        List<Projeto> GetAll();
        void Add(Projeto projeto);

    }
}
