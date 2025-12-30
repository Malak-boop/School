namespace Schoo.Repository.Irepo
{
    public interface IGenericRepo<T> where T : class
    {
        Task<IEnumerable<T>>GetAll();
        Task Save();
        Task Create(T entity);
        Task Update(T entity);
        Task Delete(int id);
        Task<T> GetById(int id);
    }
}
