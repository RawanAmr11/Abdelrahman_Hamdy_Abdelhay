using Abdelrahman_Hamdy_Abdelhay.Models;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public interface ICompetion : IGenaricRepo<Competion> 
    {
        Task<IEnumerable<Competion>> lastget();



    }
}
