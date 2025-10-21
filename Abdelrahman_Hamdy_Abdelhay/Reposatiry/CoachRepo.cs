using Abdelrahman_Hamdy_Abdelhay.Models;
using Microsoft.EntityFrameworkCore;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public class CoachRepo : GenaricRepo<Coach>, ICoach
    {
        public CoachRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<IEnumerable<Coach>> firstcoachget()
        {
            var a = await appDbContext.coaches
                .Include(a => a.Team)
                .ToListAsync();
            return a;
        }

        public async Task<IEnumerable<Coach>> secondget(int id )
        {
            var a = await appDbContext.coaches
                .Include(a => a.Team)
                .ThenInclude(a => a.Player)
                
                .ToListAsync();
            return a;

            
           

        }
    }
}
