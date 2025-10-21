using Abdelrahman_Hamdy_Abdelhay.Models;
using Microsoft.EntityFrameworkCore;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public class PlayerRepo : GenaricRepo<Player>, IPlayer
    {
        public PlayerRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

       
    }
}
