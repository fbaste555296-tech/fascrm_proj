using fas_final.domain.entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace fas_final.infrastructure.data
{
    public class MasterCrmDbContext : IdentityDbContext
    {
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyDatabase> CompanyDatabases { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<AdminAccount> AdminAccounts { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<TenantSubscription> TenantSubscriptions { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        public MasterCrmDbContext(DbContextOptions<MasterCrmDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AdminAccount>(entity =>
            {
                entity.HasKey(x => x.AdminAccountId);
                entity.Property(x => x.Username).HasMaxLength(100).IsRequired();
                entity.Property(x => x.TenantName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Role).HasMaxLength(50).IsRequired();
                entity.Property(x => x.IsActive);
                entity.HasIndex(x => new { x.TenantName, x.Username }).IsUnique();
            });

            builder.Entity<SubscriptionPlan>(entity =>
            {
                entity.HasKey(x => x.SubscriptionPlanId);
                entity.Property(x => x.PlanName).HasMaxLength(50).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(500).IsRequired();
                entity.Property(x => x.MonthlyPrice).HasPrecision(18, 2);
                entity.HasIndex(x => x.PlanName).IsUnique();
            });

            builder.Entity<TenantSubscription>(entity =>
            {
                entity.HasKey(x => x.TenantSubscriptionId);
                entity.Property(x => x.TenantName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Status).HasMaxLength(50).IsRequired();
                entity.HasOne(x => x.SubscriptionPlan).WithMany().HasForeignKey(x => x.SubscriptionPlanId).OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(x => x.TenantName).IsUnique();
            });

            builder.Entity<SystemLog>(entity =>
            {
                entity.HasKey(x => x.SystemLogId);
                entity.Property(x => x.ActorUsername).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Action).HasMaxLength(200).IsRequired();
                entity.Property(x => x.Details).HasMaxLength(2000).IsRequired();
                entity.Property(x => x.TenantName).HasMaxLength(100).IsRequired();
                entity.HasIndex(x => x.OccurredAt);
            });

            builder.Entity<Company>(entity =>
            {
                entity.HasKey(x => x.CompanyId);

                entity.Property(x => x.CompanyCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.CompanyName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.CancellationPolicyTerms)
                    .HasMaxLength(1000);

                entity.HasIndex(x => x.CompanyCode)
                    .IsUnique();
            });

            builder.Entity<CompanyDatabase>(entity =>
            {
                entity.HasKey(x => x.CompanyDatabaseId);

                entity.Property(x => x.ServerName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.DatabaseName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.CredentialKey)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.SubscriptionTier)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasOne(x => x.Company)
                    .WithMany()
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Device>(entity =>
            {
                entity.HasKey(x => x.DeviceId);

                entity.Property(x => x.DeviceCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.DeviceName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.IsActive);

                entity.Property(x => x.CreatedAt);

                entity.HasOne(x => x.Company)
                    .WithMany(x => x.Devices)
                    .HasForeignKey(x => x.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => new { x.CompanyId, x.DeviceCode })
                    .IsUnique();
            });
        }
    }
}
