namespace SchoolMSS.Repo.IRepo
{
    public interface IGenericRepo<TEntity> where TEntity : class
    {
        Task<IEnumerable<TEntity>> GetAll();
        Task<TEntity> GetById(int id);
        Task Create(TEntity entity);
        void Delete(TEntity entity);
        void Update(TEntity entity);
        Task Save();
    }
}
