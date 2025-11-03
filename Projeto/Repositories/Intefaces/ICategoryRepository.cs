using Projeto.Models;

namespace Projeto.Repositories.Intefaces
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> Categories { get; }
    }
}
