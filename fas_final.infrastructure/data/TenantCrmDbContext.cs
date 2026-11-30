using System;
using System.Collections.Generic;
using System.Text;
using fas_final.domain.entities;
using Microsoft.EntityFrameworkCore;

namespace fas_final.infrastructure.data;

public class TenantCrmDbContext : DbContext
{
    public TenantCrmDbContext(
        DbContextOptions<TenantCrmDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderDetail> SalesOrderDetails => Set<SalesOrderDetail>();
    public DbSet<ServiceAppointment> ServiceAppointments => Set<ServiceAppointment>();
    public DbSet<ServiceJob> ServiceJobs => Set<ServiceJob>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<LoyaltyReward> LoyaltyRewards => Set<LoyaltyReward>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<ManagerPermission> ManagerPermissions => Set<ManagerPermission>();
    public DbSet<CustomerInquiry> CustomerInquiries => Set<CustomerInquiry>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<CustomerNotification> CustomerNotifications => Set<CustomerNotification>();
    public DbSet<CustomerFeedback> CustomerFeedback => Set<CustomerFeedback>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);


        builder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.ProductId);

            entity.Property(x => x.ProductCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.ProductName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            entity.HasIndex(x => x.ProductCode)
                .IsUnique();
        });

        builder.Entity<Subscription>(entity =>
        {
            entity.HasKey(x => x.SubscriptionId);
            entity.Property(x => x.TenantName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Tier).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(50).IsRequired();
        });

        builder.Entity<LoyaltyReward>(entity =>
        {
            entity.HasKey(x => x.RewardId);
            entity.Property(x => x.RewardName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.DiscountDescription).HasMaxLength(500).IsRequired();
        });

        builder.Entity<Technician>(entity =>
        {
            entity.HasKey(x => x.TechnicianId);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Specialization).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ContactNumber).HasMaxLength(50);
            entity.Property(x => x.Email).HasMaxLength(200);
            entity.Property(x => x.Status).HasMaxLength(50).IsRequired();
        });

        builder.Entity<Branch>(entity =>
        {
            entity.HasKey(x => x.BranchId);
            entity.Property(x => x.BranchName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.ContactNumber).HasMaxLength(50);
        });

        builder.Entity<ManagerPermission>(entity =>
        {
            entity.HasKey(x => x.PermissionId);
            entity.Property(x => x.ModuleName).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.ModuleName).IsUnique();
        });

        builder.Entity<CustomerInquiry>(entity =>
        {
            entity.HasKey(x => x.InquiryId);
            entity.Property(x => x.CustomerName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ContactInfo).HasMaxLength(200);
            entity.Property(x => x.ServiceConcern).HasMaxLength(1000);
            entity.Property(x => x.Status).HasMaxLength(50).IsRequired();
        });

        builder.Entity<Invoice>(entity =>
        {
            entity.HasKey(x => x.InvoiceId);
            entity.Property(x => x.ServiceAmount).HasPrecision(18, 2);
            entity.Property(x => x.Tax).HasPrecision(18, 2);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.Property(x => x.PaymentMethod).HasMaxLength(50);
            entity.Property(x => x.PaymentStatus).HasMaxLength(50).IsRequired();
        });

        builder.Entity<CustomerNotification>(entity =>
        {
            entity.HasKey(x => x.NotificationId);
            entity.Property(x => x.Channel).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Message).HasMaxLength(2000).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(50).IsRequired();
        });

        builder.Entity<CustomerFeedback>(entity =>
        {
            entity.HasKey(x => x.FeedbackId);
            entity.Property(x => x.Comments).HasMaxLength(2000);
            entity.ToTable(table => table.HasCheckConstraint("CK_CustomerFeedback_Rating", "Rating >= 1 AND Rating <= 5"));
        });

        builder.Entity<Customer>(entity =>
        {
            entity.HasKey(x => x.CustomerId);

            entity.Property(x => x.CustomerCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.CustomerName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.ContactNumber)
                .HasMaxLength(50);

            entity.Property(x => x.EmailAddress)
                .HasMaxLength(200);

            entity.Property(x => x.Address)
                .HasMaxLength(500);

            entity.Property(x => x.SyncStatus)
                .HasMaxLength(50);

            entity.HasIndex(x => x.CustomerCode)
                .IsUnique();
        });

        builder.Entity<Supplier>(entity =>
        {
            entity.HasKey(x => x.SupplierId);

            entity.Property(x => x.SupplierCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.SupplierName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.ContactPerson)
                .HasMaxLength(200);

            entity.Property(x => x.ContactNumber)
                .HasMaxLength(50);

            entity.Property(x => x.EmailAddress)
                .HasMaxLength(200);

            entity.Property(x => x.Address)
                .HasMaxLength(500);

            entity.HasIndex(x => x.SupplierCode)
                .IsUnique();
        });

        builder.Entity<SalesOrder>(entity =>
        {
            entity.HasKey(x => x.SalesOrderId);

            entity.Property(x => x.SalesOrderCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            entity.Property(x => x.Status)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.SalesOrderCode)
                .IsUnique();
        });

        builder.Entity<SalesOrderDetail>(entity =>
        {
            entity.HasKey(x => x.SalesOrderDetailId);

            entity.Property(x => x.Quantity)
                .HasPrecision(18, 2);

            entity.Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(x => x.TotalPrice)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.SalesOrder)
                .WithMany(x => x.SalesOrderDetails)
                .HasForeignKey(x => x.SalesOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ServiceAppointment>(entity =>
        {
            entity.HasKey(x => x.AppointmentId);

            entity.Property(x => x.AppointmentCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.ServiceType)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.AirconBrand)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.AirconModel)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.AirconHorsePower)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.AirconType)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.ServiceAddress)
                .HasMaxLength(500);

            entity.Property(x => x.Notes)
                .HasMaxLength(500);

            entity.Property(x => x.CancellationPolicyTerms)
                .HasMaxLength(1000);

            entity.Property(x => x.CancellationReason)
                .HasMaxLength(500);

            entity.Property(x => x.ManagerOverrideBy)
                .HasMaxLength(100);

            entity.Property(x => x.SyncStatus)
                .HasMaxLength(50);

            entity.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.AppointmentCode)
                .IsUnique();
        });

        builder.Entity<ServiceJob>(entity =>
        {
            entity.HasKey(x => x.ServiceJobId);

            entity.Property(x => x.JobCode)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.JobStatus)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Priority)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.PartsUsed)
                .HasMaxLength(500);

            entity.Property(x => x.LaborCost)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.ServiceAppointment)
                .WithMany()
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.JobCode)
                .IsUnique();
        });

        builder.Entity<Inventory>(entity =>
        {
            entity.HasKey(x => x.InventoryId);

            entity.Property(x => x.QuantityOnHand)
                .HasPrecision(18, 2);

            entity.Property(x => x.ReorderLevel)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
