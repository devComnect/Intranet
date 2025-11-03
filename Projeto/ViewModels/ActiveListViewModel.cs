using Projeto.Models;

namespace Projeto.ViewModels
{
    public class ActiveListViewModel
    {
        public IEnumerable<Active> Actives { get; set; }
        public string CategoryCurrent { get; set; }
    }
}
