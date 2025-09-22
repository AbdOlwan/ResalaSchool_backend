using DAL.Entities;
using DAL.Repositories.Interfaces.Public;

namespace DAL.Repositories.Interfaces.Headers
{
    public interface ITermRepository : IGenericRepository<Term>
    {
         Task<IEnumerable<Term>> GetTermsByGrradIdAsync(int gradeid);
    }
    
}
