
using Abdelrahman_Hamdy_Abdelhay.Models;
using Microsoft.EntityFrameworkCore;

namespace Abdelrahman_Hamdy_Abdelhay.Reposatiry
{
    public class GenaricRepo<T> : IGenaricRepo<T> where T : class
    {

        protected readonly AppDbContext appDbContext;

        public GenaricRepo(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public async Task<T> Creat(T t)
        {
            var a = await appDbContext.Set<T>().AddAsync(t);
            await appDbContext.SaveChangesAsync();
            return t;
        }

        public async Task Delete(T t)
        {
              appDbContext.Set<T>().Remove(t);
            await appDbContext.SaveChangesAsync();

        }

        public async Task<IEnumerable<T>> GetAll()
        {
            var a = await appDbContext.Set<T>().ToListAsync();
            return a;   
        }

        public async Task<T> GetById(int id)
        {
            return  appDbContext.Set<T>().Find(id);
            

        }

        public async Task<T> Update(T t)
        {
          appDbContext.Set<T>().Update(t);
            await appDbContext.SaveChangesAsync();
            return t;
        }
    }
}
