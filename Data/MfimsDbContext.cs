using Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class MfimsDbContext : DbContext
    {

        public MfimsDbContext(DbContextOptions<MfimsDbContext> options) : base(options)
        {
            
        }

        // DbSets (Tables)
        public DbSet<Municipality> Municipalities { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Taxpayer> Taxpayers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //  Composite Key (UserRole)
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            //  User → Municipality
            modelBuilder.Entity<User>()
                .HasOne(u => u.Municipality)
                .WithMany(m => m.Users)
                .HasForeignKey(u => u.MunicipalityId)
                .OnDelete(DeleteBehavior.Restrict);

            //  Taxpayer → Municipality
            modelBuilder.Entity<Taxpayer>()
                .HasOne(t => t.Municipality)
                .WithMany(m => m.Taxpayers)
                .HasForeignKey(t => t.MunicipalityId)
                .OnDelete(DeleteBehavior.Restrict);

            //  Invoice → Taxpayer
            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Taxpayer)
                .WithMany(t => t.Invoices)
                .HasForeignKey(i => i.TaxpayerId)
                .OnDelete(DeleteBehavior.Restrict);

            //  Payment → Invoice
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Invoice)
                .WithMany(i => i.Payments)
                .HasForeignKey(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
