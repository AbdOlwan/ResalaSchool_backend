using System.Linq.Expressions;

namespace DAL.Repositories.Interfaces.Public
{
    public interface IGenericRepository<T> where T : class
    {
        // من الكود الخاص بك (ممتاز)
        Task<T?> GetByIdAsync(int id);

        // من الكود الخاص بك (ممتاز وأكثر مرونة)
        Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            string? includeProperties = null
        );

        // من الكود الخاص بك (ممتاز)
        Task<T?> FindFirstOrDefaultAsync(
            Expression<Func<T, bool>> predicate,
            string? includeProperties = null
        );

        // [إضافة] دوال مساعدة ضرورية من اقتراحي
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);


        // عمليات أساسية
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
    }
}