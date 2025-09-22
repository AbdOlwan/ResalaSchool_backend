using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Headers;
using Microsoft.EntityFrameworkCore;
using Shared_Layer.DTOs;

namespace DAL.Repositories.Implementations.Headers
{
    public class TermRepository : GenericRepository<Term>, ITermRepository
    {
        private readonly AppDbContext _context;
        public TermRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        // يمكن إضافة دوال مخصصة للـ Term هنا إذا لزم الأمر

       public async Task<IEnumerable<Term>> GetTermsByGrradIdAsync(int gradeid)
        {
            return await _context.Terms.Where(t=> t.GradeId == gradeid).ToListAsync();
        }
    }
}
