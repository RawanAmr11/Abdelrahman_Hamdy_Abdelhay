using Abdelrahman_Hamdy_Abdelhay.Models;
using Microsoft.EntityFrameworkCore;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public class CompetionRepo : GenaricRepo<Competion>, ICompetion
    {
        public CompetionRepo(Models.AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public async Task<IEnumerable<Competion>> lastget()
        {
            var a = await appDbContext.competions
                .Include(s => s.Teams)
                .ThenInclude(o=>o.Player)
                .ToListAsync();
            return a;
        }
    }
}
