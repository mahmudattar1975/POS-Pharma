using PharmaApp.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace PharmaApp.DataBase
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pos> Pos { get; set; }
        public DbSet<PosItem> PosItems { get; set; }
        public DbSet<Cashier> Cashiers { get; set; }
        public DbSet<CommissionItem> CommissionItems { get; set; }
        public DbSet<PosReturn> PosReturns { get; set; }
        public DbSet<PosReturnItem> PosReturnItems { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<PosPayment> PosPayments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Financial/audit records must never silently cascade-delete - e.g. deleting a
            // Cashier should not wipe out their entire sales history, and it also happens to be
            // what SQL Server requires here anyway (multiple cascade paths reach Cashier/Pos
            // through pos_return + pos_return_item, which it refuses to create by default).
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Barcode is the only item key now that dbo.item is gone; index it for the
            // commission lookup and per-item reporting queries.
            modelBuilder.Entity<PosItem>().HasIndex(i => i.Barcode);
            modelBuilder.Entity<CommissionItem>().HasIndex(c => c.Barcode);
        }
    }
}
