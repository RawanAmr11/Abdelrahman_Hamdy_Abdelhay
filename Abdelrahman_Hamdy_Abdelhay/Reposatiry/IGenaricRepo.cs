namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public interface IGenaricRepo<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> Creat(T t);
        Task<T> Update(T t);
        Task Delete(T t);
        Task<T> GetById(int id);
    }
}
