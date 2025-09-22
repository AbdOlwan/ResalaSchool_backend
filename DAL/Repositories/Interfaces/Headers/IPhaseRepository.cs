using DAL.Entities;
using DAL.Repositories.Interfaces.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Interfaces.Headers
{
    public interface IPhaseRepository : IGenericRepository<Phase>
    {
        // يمكن إضافة دوال مخصصة للـ Phase هنا إذا لزم الأمر
    }
}
