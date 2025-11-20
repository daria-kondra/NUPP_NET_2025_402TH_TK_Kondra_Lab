using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StadiumSystem.Infrastructure.Models;

namespace StadiumSystem.Infrastructure
{
    public class StadiumContext : IdentityDbContext<StadiumUser>
    {
        public DbSet<TicketModel> Tickets { get; set; }
        public DbSet<StandardTicketModel> StandardTickets { get; set; }
        public DbSet<VipTicketModel> VipTickets { get; set; }
        public DbSet<VisitorModel> Visitors { get; set; }

        public StadiumContext(DbContextOptions<StadiumContext> options) : base(options)
        {
        }

        public StadiumContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=stadium.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TicketModel>().ToTable("Tickets");
            modelBuilder.Entity<StandardTicketModel>().ToTable("StandardTickets");
            modelBuilder.Entity<VipTicketModel>().ToTable("VipTickets");

            modelBuilder.Entity<VisitorModel>()
                .HasMany(v => v.Tickets)
                .WithOne(t => t.Visitor)
                .HasForeignKey(t => t.VisitorId);
        }
    }
}