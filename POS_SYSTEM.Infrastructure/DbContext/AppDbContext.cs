using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using POS_SYSTEM.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using POS_SYSTEM.Domain.Entities;

namespace POS_SYSTEM.Infrastructure.DbContext
{
    public class AppDbContext : IdentityDbContext<ApplicationUser,ApplicationRole,Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        
        }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            //================ Entity Configuration ================//

            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.HasKey(x => x.TenantId);

                entity.Property(x => x.BusinessName).IsRequired().HasMaxLength(200);
                entity.Property(x => x.BusinessType).HasMaxLength(100);
                entity.Property(x => x.Email).HasMaxLength(150);
                entity.Property(x => x.Phone).HasMaxLength(20);
                entity.Property(x => x.Address).HasMaxLength(500);
            });

            modelBuilder.Entity<Branch>(entity =>
            {
                entity.HasKey(x => x.BranchId);
                entity.Property(x => x.BranchName).IsRequired().HasMaxLength(150);
                entity.Property(x => x.BranchCode).HasMaxLength(50);
                entity.Property(x => x.City).HasMaxLength(100);
                entity.Property(x => x.State).HasMaxLength(100);
                entity.Property(x => x.Pincode).HasMaxLength(10);
            });
            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(x => x.SubscriptionId);

                entity.Property(x => x.UserLimit)
                      .IsRequired();

                entity.Property(x => x.StartDate)
                      .IsRequired();

                entity.Property(x => x.EndDate)
                      .IsRequired();
            });
            modelBuilder.Entity<UserBranch>(entity =>
            {
                entity.HasKey(x => x.UserBranchId);
            });

            //================ Relationships ================//

            modelBuilder.Entity<ApplicationUser>()
                .HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Branch>()
                .HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subscription>()
                .HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserBranch>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserBranch>()
                .HasOne<Branch>()
                .WithMany()
                .HasForeignKey(x => x.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            //----------------Indexes------------------------//
            modelBuilder.Entity<Tenant>().HasIndex(x => x.BusinessName);
            modelBuilder.Entity<ApplicationUser>().HasIndex(x => x.TenantId);
            modelBuilder.Entity<Branch>().HasIndex(x => new { x.TenantId, x.BranchCode }).IsUnique();
            modelBuilder.Entity<Subscription>().HasIndex(x => x.TenantId);
            modelBuilder.Entity<UserBranch>().HasIndex(x => new { x.UserId, x.BranchId }).IsUnique();
        }

    }
}
