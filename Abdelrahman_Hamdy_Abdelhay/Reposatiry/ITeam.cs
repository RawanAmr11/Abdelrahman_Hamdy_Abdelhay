using Abdelrahman_Hamdy_Abdelhay.Models;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public interface ITeam : IGenaricRepo<Team>
    {
       Task<IEnumerable<Team>> getteam();



    }
}
