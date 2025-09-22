using DAL.Entities;
using DAL.Repositories.Interfaces.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Interfaces.Exercieses
{
    // [الحل]: سنجعلها ترث من الواجهة الأساسية التي سننشئها في الخطوة التالية
    public interface IUserExerciseAttemptRepository : IGenericRepository<UserExerciseAttempt>
    {
        // يمكنك إضافة أي دوال خاصة بهذا الكيان هنا مستقبلاً
    }
}
