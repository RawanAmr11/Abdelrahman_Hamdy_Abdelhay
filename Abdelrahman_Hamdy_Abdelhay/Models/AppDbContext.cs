using Microsoft.EntityFrameworkCore;

namespace Abdelrahman_Hamdy_Abdelhay.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Coach> coaches { get; set; }
        public DbSet<Player> players { get; set; }
        public DbSet<Team> teams { get; set; }  
        public DbSet<Competion> competions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Coach>()
                .HasOne(a => a.Team)
                .WithOne(d => d.Coachh)
                .HasForeignKey<Team>( a=> a.CID);
            modelBuilder.Entity<Player>()
                .HasOne(a => a.Team)
                .WithMany(s => s.Player);




            modelBuilder.Entity<Team>()
                .HasMany(o => o.Competion)
                .WithMany(p => p.Teams);

            modelBuilder.Entity<Player>()
                .HasData(
                new Player
                {
                    Id =1 ,FullName="Abdelrahman" ,Position ="GoalKeeper" ,Age=17 ,TeamId =1
                });

            modelBuilder.Entity<Team>()
             .HasData(
                new Team
                {
                    Id = 1,
                    Name = "Liver",
                    City = "cairo",
                    CID = 1
                });

            modelBuilder.Entity<Competion>()
                .HasData(
                new Competion
                {
                    Id =1, Title="ArabIdel" ,Location ="egypt" 
                });

            modelBuilder.Entity<Coach>()
                .HasData(
                new Coach
                {
                    Id = 1 ,Name ="Ahmed" ,Specilization ="Football" ,ExperianceYear = 5
                });
        }



    }
}
