using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Projeto.Models;

namespace Projeto.Repositories.Intefaces
{
    public interface IActiveRepository
    {
        IEnumerable<Active> Actives { get; }

        IEnumerable<Category> Categories { get; }

       

        Active GetActiveById(int ActiveId);
        
        IEnumerable<Active> GetActivesByGeneratorId(String generatorId);

 


        void Add(Active active);

    }
}
