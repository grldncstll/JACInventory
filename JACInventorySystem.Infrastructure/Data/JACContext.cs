using Microsoft.EntityFrameworkCore;
using JACInventorySystem.Domain.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace JACInventorySystem.Infrastructure.Data
{
    public class JACContext : DbContext
    {
        public JACContext(DbContextOptions<JACContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<ProductInventory> Products { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<TransactionHistory> TransactionHistories { get; set; }
        public DbSet<TransactionItem> TransactionItems { get; set; }
        public DbSet<EmployeeAuditLog> EmployeeAuditLogs { get; set; }
        public DbSet<PasswordResetCode> PasswordResetCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Orders ↔ ProductInventory (many-to-one)
            modelBuilder.Entity<Orders>()
                .HasOne(o => o.ProductInventory)
                .WithMany(p => p.Orders)
                .HasForeignKey(o => o.ProductInventoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // TransactionHistory ↔ TransactionItem (one-to-many)
            modelBuilder.Entity<TransactionItem>()
                .HasOne(ti => ti.TransactionHistory)
                .WithMany(th => th.Items)
                .HasForeignKey(ti => ti.TransactionHistoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // TransactionItem ↔ ProductInventory (many-to-one)
            // TransactionItem ↔ ProductInventory (many-to-one)
            modelBuilder.Entity<TransactionItem>()
                .HasOne<ProductInventory>()
                .WithMany()
                .HasForeignKey(ti => ti.ProductInventoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // PasswordResetCode ↔ User (many-to-one)
            modelBuilder.Entity<PasswordResetCode>()
                .HasOne(prc => prc.User)
                .WithMany()
                .HasForeignKey(prc => prc.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}