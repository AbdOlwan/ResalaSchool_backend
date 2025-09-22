using DAL.Context;
using DAL.Entities;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Interfaces.Headers;

namespace DAL.Repositories.Implementations.Headers
{
    public class PhaseRepository : GenericRepository<Phase>, IPhaseRepository
    {
        public PhaseRepository(AppDbContext context) : base(context)
        {
        }

        // يمكن إضافة دوال مخصصة للـ Phase هنا إذا لزم الأمر
    }
}
