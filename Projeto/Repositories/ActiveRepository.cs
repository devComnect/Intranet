using Microsoft.EntityFrameworkCore;
using Projeto.Context;
using Projeto.Models;
using Projeto.Repositories.Intefaces;

namespace Projeto.Repositories
{
    public class ActiveRepository : IActiveRepository
    {
        private readonly AppDbContext _context;
        public ActiveRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Active> Actives => _context.Actives.Include(c => c.Category);
        public IEnumerable<Category> Categories => _context.Categories;
        public Active GetActiveById(int ActiveId)
        {
            return _context.Actives.FirstOrDefault(a => a.ActiveId == ActiveId);
        }

        

        public IEnumerable<Active> GetActivesByGeneratorId(string generatorId)
        {
            return _context.Actives.Where(a => a.GeneratorId == generatorId).Include(c => c.Category);
        }



        public void Add(Active active)
        {
            _context.Actives.Add(active);
            _context.SaveChanges();
        }
    }
}
