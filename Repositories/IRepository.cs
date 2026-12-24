namespace SkillConnect.Practice.Repositories
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query(bool tracking = false);
        Task<T?> GetByIdAsync(params object[] keyValues);
        void Add(T entity);
        void Remove(T entity);
    }
}
