using Microsoft.EntityFrameworkCore;
using StadiumSystem.Infrastructure.Models;

namespace StadiumSystem.Infrastructure
{
    public class StadiumContext : DbContext
    {
        public DbSet<TicketModel> Tickets { get; set; }
        public DbSet<StandardTicketModel> StandardTickets { get; set; }
        public DbSet<VipTicketModel> VipTickets { get; set; }
        public DbSet<VisitorModel> Visitors { get; set; }

        public StadiumContext()
        {
            Database.Migrate();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=stadium.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TicketModel>().ToTable("Tickets");

            modelBuilder.Entity<StandardTicketModel>().ToTable("StandardTickets");
            modelBuilder.Entity<VipTicketModel>().ToTable("VipTickets");


            modelBuilder.Entity<VisitorModel>()
                .HasMany(v => v.Tickets)
                .WithOne(t => t.Visitor)
                .HasForeignKey(t => t.VisitorId);

            base.OnModelCreating(modelBuilder);
        }
    }
}