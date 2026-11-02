using System;
using System.Collections.Generic;
using Indy3ShopInvoicing.Models;
using Microsoft.EntityFrameworkCore;

namespace Indy3ShopInvoicing.Data;

public partial class Indy3ShopInvoicingContext : DbContext
{
    public Indy3ShopInvoicingContext(DbContextOptions<Indy3ShopInvoicingContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Distributor> Distributors { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceLineItem> InvoiceLineItems { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentType> PaymentTypes { get; set; }

    public virtual DbSet<RegistrationAccessCode> RegistrationAccessCodes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Technician> Technicians { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<WorkOrder> WorkOrders { get; set; }

    public virtual DbSet<WorkOrderLabor> WorkOrderLabors { get; set; }

    public virtual DbSet<WorkOrderNote> WorkOrderNotes { get; set; }

    public virtual DbSet<WorkOrderPart> WorkOrderParts { get; set; }

    public virtual DbSet<WorkOrderTechnician> WorkOrderTechnicians { get; set; }

    public virtual DbSet<WorkOrderWaste> WorkOrderWastes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__AppUsers__1788CCAC8841E0CE");

            entity.HasIndex(e => e.Username, "UQ__AppUsers__536C85E4B6843D36").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.LastLoginAt).HasPrecision(0);

            // Delete line 61 when Hashing is implemented
            entity.Property(e => e.Password).HasMaxLength(255);

            //entity.Property(e => e.PasswordHash).HasMaxLength(255);

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.AppUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUsers_Roles");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64B83AC5E5F6");

            entity.HasIndex(e => new { e.LastName, e.FirstName }, "IX_Customers_Name");

            entity.HasIndex(e => e.Phone, "IX_Customers_Phone");

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.AddressLine1).HasMaxLength(255);
            entity.Property(e => e.AddressLine2).HasMaxLength(255);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.State).HasMaxLength(50);
        });

        modelBuilder.Entity<Distributor>(entity =>
        {
            entity.HasKey(e => e.DistributorId).HasName("PK__Distribu__FD1AEBBE73B5A74F");

            entity.Property(e => e.DistributorId).HasColumnName("DistributorID");
            entity.Property(e => e.AccountNumber).HasMaxLength(100);
            entity.Property(e => e.DistributorName).HasMaxLength(150);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.Website).HasMaxLength(255);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__Invoices__D796AAD53558BB07");

            entity.HasIndex(e => e.WorkOrderId, "UQ__Invoices__AE75517487148F4D").IsUnique();

            entity.HasIndex(e => e.InvoiceNumber, "UQ__Invoices__D776E981A33C769B").IsUnique();

            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.AmountPaid).HasColumnType("money");
            entity.Property(e => e.CardFees).HasColumnType("money");
            entity.Property(e => e.CreatedByUserId).HasColumnName("CreatedByUserID");
            entity.Property(e => e.CustomerNameSnapshot).HasMaxLength(201);
            entity.Property(e => e.CustomerPhoneSnapshot).HasMaxLength(30);
            entity.Property(e => e.InvoiceDate).HasPrecision(0);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.RemainingBalance).HasColumnType("money");
            entity.Property(e => e.Subtotal).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.VehicleDescriptionSnapshot).HasMaxLength(255);
            entity.Property(e => e.Vinsnapshot)
                .HasMaxLength(17)
                .HasColumnName("VINSnapshot");
            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoices_AppUsers");

            entity.HasOne(d => d.WorkOrder).WithOne(p => p.Invoice)
                .HasForeignKey<Invoice>(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoices_WorkOrders");
        });

        modelBuilder.Entity<InvoiceLineItem>(entity =>
        {
            entity.HasKey(e => e.InvoiceLineItemId).HasName("PK__InvoiceL__70466D40C98C61B4");

            entity.Property(e => e.InvoiceLineItemId).HasColumnName("InvoiceLineItemID");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.LineTotal).HasColumnType("money");
            entity.Property(e => e.LineType).HasMaxLength(30);
            entity.Property(e => e.PartNumber).HasMaxLength(100);
            entity.Property(e => e.UnitPrice).HasColumnType("money");

            entity.HasOne(d => d.Invoice).WithMany(p => p.InvoiceLineItems)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InvoiceLines_Invoices");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A58A588A4BC");

            entity.HasIndex(e => e.WorkOrderId, "IX_Payments_WorkOrder");

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.CardFeeAmount).HasColumnType("money");
            entity.Property(e => e.PaymentAmount).HasColumnType("money");
            entity.Property(e => e.PaymentDate).HasPrecision(0);
            entity.Property(e => e.PaymentTypeId).HasColumnName("PaymentTypeID");
            entity.Property(e => e.RecordedByUserId).HasColumnName("RecordedByUserID");
            entity.Property(e => e.TotalCharged).HasColumnType("money");
            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");

            entity.HasOne(d => d.PaymentType).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_PaymentTypes");

            entity.HasOne(d => d.RecordedByUser).WithMany(p => p.Payments)
                .HasForeignKey(d => d.RecordedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_AppUsers");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.Payments)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_WorkOrders");
        });

        modelBuilder.Entity<PaymentType>(entity =>
        {
            entity.HasKey(e => e.PaymentTypeId).HasName("PK__PaymentT__BA430B15D38FA80A");

            entity.HasIndex(e => e.PaymentTypeName, "UQ__PaymentT__3861D9621537B825").IsUnique();

            entity.Property(e => e.PaymentTypeId).HasColumnName("PaymentTypeID");
            entity.Property(e => e.PaymentTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<RegistrationAccessCode>(entity =>
        {
            entity.HasKey(e => e.AccessCodeId).HasName("PK__Registra__198FAA459C7DF9DF");

            // Delete line 206 when Hashing is available 
            entity.HasIndex(e => e.AccessCode, "UQ__Registra__7A0AE491B5DF6F7A").IsUnique();
            //entity.HasIndex(e => e.AccessCodeHash, "UQ__Registra__7A0AE491B5DF6F7A").IsUnique();

            entity.Property(e => e.AccessCodeId).HasColumnName("AccessCodeID");

            // Delete line 214 when Hashing is available
            entity.Property(e => e.AccessCode).HasMaxLength(255);
            //entity.Property(e => e.AccessCodeHash).HasMaxLength(255);

            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.CreatedByUserId).HasColumnName("CreatedByUserID");
            entity.Property(e => e.ExpiresAt).HasPrecision(0);
            entity.Property(e => e.UsedAt).HasPrecision(0);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.RegistrationAccessCodes)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_AccessCodes_AppUsers");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3A3D4CD377");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__8A2B6160090A43AE").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Technician>(entity =>
        {
            entity.HasKey(e => e.TechnicianId).HasName("PK__Technici__301F82C1500E6D9C");

            entity.HasIndex(e => e.EmployeeNumber, "UQ__Technici__8D663598BC091157").IsUnique();

            entity.Property(e => e.TechnicianId).HasColumnName("TechnicianID");
            entity.Property(e => e.EmployeeNumber).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.VehicleId).HasName("PK__Vehicles__476B54B2ECB26F14");

            entity.HasIndex(e => e.Vin, "UQ__Vehicles__C5DF234C5294D973").IsUnique();

            entity.Property(e => e.VehicleId).HasColumnName("VehicleID");
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.LicensePlate).HasMaxLength(20);
            entity.Property(e => e.LicenseState).HasMaxLength(50);
            entity.Property(e => e.Make).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.TrimLevel).HasMaxLength(100);
            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .HasColumnName("VIN");

            entity.HasOne(d => d.Customer).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicles_Customers");
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.WorkOrderId).HasName("PK__WorkOrde__AE755175CACBBCA8");

            entity.HasIndex(e => e.CustomerId, "IX_WorkOrders_Customer");

            entity.HasIndex(e => e.Status, "IX_WorkOrders_Status");

            entity.HasIndex(e => e.VehicleId, "IX_WorkOrders_Vehicle");

            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");
            entity.Property(e => e.CardFees).HasColumnType("money");
            entity.Property(e => e.CompletedAt).HasPrecision(0);
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.CreatedByUserId).HasColumnName("CreatedByUserID");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.StartedAt).HasPrecision(0);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.StatusPin).HasMaxLength(20);
            entity.Property(e => e.Subtotal).HasColumnType("money");
            entity.Property(e => e.TotalDue).HasColumnType("money");
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.VehicleId).HasColumnName("VehicleID");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkOrders_AppUsers");

            entity.HasOne(d => d.Customer).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkOrders_Customers");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkOrders_Vehicles");
        });

        modelBuilder.Entity<WorkOrderLabor>(entity =>
        {
            entity.HasKey(e => e.LaborId).HasName("PK__WorkOrde__A8D21A3AF1520F64");

            entity.ToTable("WorkOrderLabor");

            entity.Property(e => e.LaborId).HasColumnName("LaborID");
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.HourlyRate).HasColumnType("money");
            entity.Property(e => e.LaborTitle).HasMaxLength(255);
            entity.Property(e => e.TechnicianId).HasColumnName("TechnicianID");
            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");

            entity.HasOne(d => d.Technician).WithMany(p => p.WorkOrderLabors)
                .HasForeignKey(d => d.TechnicianId)
                .HasConstraintName("FK_WOLabor_Technicians");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderLabors)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WOLabor_WorkOrders");
        });

        modelBuilder.Entity<WorkOrderNote>(entity =>
        {
            entity.HasKey(e => e.NoteId).HasName("PK__WorkOrde__EACE357F2C1FB366");

            entity.HasIndex(e => e.WorkOrderId, "IX_Notes_WorkOrder");

            entity.Property(e => e.NoteId).HasColumnName("NoteID");
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.NoteType).HasMaxLength(20);
            entity.Property(e => e.UpdatedAt).HasPrecision(0);
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");

            entity.HasOne(d => d.User).WithMany(p => p.WorkOrderNotes)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WONotes_AppUsers");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderNotes)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WONotes_WorkOrders");
        });

        modelBuilder.Entity<WorkOrderPart>(entity =>
        {
            entity.HasKey(e => e.WorkOrderPartId).HasName("PK__WorkOrde__53622A6FAA3C2F58");

            entity.Property(e => e.WorkOrderPartId).HasColumnName("WorkOrderPartID");
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.DistributorId).HasColumnName("DistributorID");
            entity.Property(e => e.PartName).HasMaxLength(255);
            entity.Property(e => e.PartNumber).HasMaxLength(100);
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");

            entity.HasOne(d => d.Distributor).WithMany(p => p.WorkOrderParts)
                .HasForeignKey(d => d.DistributorId)
                .HasConstraintName("FK_WOParts_Distributors");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderParts)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WOParts_WorkOrders");
        });

        modelBuilder.Entity<WorkOrderTechnician>(entity =>
        {
            entity.HasKey(e => e.WorkOrderTechnicianId).HasName("PK__WorkOrde__C1CF6132D63E603A");

            entity.Property(e => e.WorkOrderTechnicianId).HasColumnName("WorkOrderTechnicianID");
            entity.Property(e => e.TechnicianId).HasColumnName("TechnicianID");
            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");

            entity.HasOne(d => d.Technician).WithMany(p => p.WorkOrderTechnicians)
                .HasForeignKey(d => d.TechnicianId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WOTech_Technicians");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderTechnicians)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WOTech_WorkOrders");
        });

        modelBuilder.Entity<WorkOrderWaste>(entity =>
        {
            entity.HasKey(e => e.WasteId).HasName("PK__WorkOrde__716E5521C85D540E");

            entity.ToTable("WorkOrderWaste");

            entity.Property(e => e.WasteId).HasColumnName("WasteID");
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.UnitPrice).HasColumnType("money");
            entity.Property(e => e.WasteTitle).HasMaxLength(255);
            entity.Property(e => e.WorkOrderId).HasColumnName("WorkOrderID");

            entity.HasOne(d => d.WorkOrder).WithMany(p => p.WorkOrderWastes)
                .HasForeignKey(d => d.WorkOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WOWaste_WorkOrders");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
