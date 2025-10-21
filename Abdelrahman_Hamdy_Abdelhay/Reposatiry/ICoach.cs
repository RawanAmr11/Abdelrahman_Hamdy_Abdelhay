
using Abdelrahman_Hamdy_Abdelhay.Models;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public interface ICoach :IGenaricRepo<Coach>
    {
        Task<IEnumerable<Coach>> firstcoachget();

        Task<IEnumerable<Coach>> secondget(int id);
    }
}
