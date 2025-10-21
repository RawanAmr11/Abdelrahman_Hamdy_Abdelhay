using Abdelrahman_Hamdy_Abdelhay.Models;
using Microsoft.EntityFrameworkCore;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public class TeamRepo : GenaricRepo<Team>, ITeam
    {
        public TeamRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }
        public async Task<IEnumerable<Team>> getteam()
        {
            var a = await appDbContext.teams
                .Include(a => a.Competion)
                .ToListAsync();
            return a;
        }
    }
}
