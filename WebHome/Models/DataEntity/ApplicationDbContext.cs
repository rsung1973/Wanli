using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebHome.Models.DataEntity;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Amenities> Amenities { get; set; }

    public virtual DbSet<Areas> Areas { get; set; }

    public virtual DbSet<AuditLog> AuditLog { get; set; }

    public virtual DbSet<Campgrounds> Campgrounds { get; set; }

    public virtual DbSet<Customers> Customers { get; set; }

    public virtual DbSet<MaintenanceRequests> MaintenanceRequests { get; set; }

    public virtual DbSet<Payments> Payments { get; set; }

    public virtual DbSet<RatePlans> RatePlans { get; set; }

    public virtual DbSet<Rates> Rates { get; set; }

    public virtual DbSet<ReservationItems> ReservationItems { get; set; }

    public virtual DbSet<ReservationStatuses> ReservationStatuses { get; set; }

    public virtual DbSet<Reservations> Reservations { get; set; }

    public virtual DbSet<Reviews> Reviews { get; set; }

    public virtual DbSet<SiteAmenities> SiteAmenities { get; set; }

    public virtual DbSet<SiteBlocks> SiteBlocks { get; set; }

    public virtual DbSet<SitePhotos> SitePhotos { get; set; }

    public virtual DbSet<SiteTypes> SiteTypes { get; set; }

    public virtual DbSet<Sites> Sites { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Amenities>(entity =>
        {
            entity.HasKey(e => e.AmenityId).HasName("PK__Amenitie__842AF50B1749AAD6");

            entity.HasIndex(e => e.Code, "UQ__Amenitie__A25C5AA7398A2BEE").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Areas>(entity =>
        {
            entity.HasKey(e => e.AreaId).HasName("PK__Areas__70B820488584D49C");

            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.SortOrder).HasDefaultValue(0);

            entity.HasOne(d => d.Campground).WithMany(p => p.Areas)
                .HasForeignKey(d => d.CampgroundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Areas_Campgrounds");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditId).HasName("PK__AuditLog__A17F2398C3792D9F");

            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EntityId).HasMaxLength(100);
            entity.Property(e => e.EntityName).HasMaxLength(200);
        });

        modelBuilder.Entity<Campgrounds>(entity =>
        {
            entity.HasKey(e => e.CampgroundId).HasName("PK__Campgrou__18C08999592A042B");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.TimeZone).HasMaxLength(50);
        });

        modelBuilder.Entity<Customers>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D85091DE8D");

            entity.HasIndex(e => e.Email, "IX_Customers_Email");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(320);
            entity.Property(e => e.FirstName).HasMaxLength(200);
            entity.Property(e => e.LastName).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<MaintenanceRequests>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Maintena__33A8517A72360258");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Open");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Campground).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.CampgroundId)
                .HasConstraintName("FK_MaintenanceRequests_Campgrounds");

            entity.HasOne(d => d.Site).WithMany(p => p.MaintenanceRequests)
                .HasForeignKey(d => d.SiteId)
                .HasConstraintName("FK_MaintenanceRequests_Sites");
        });

        modelBuilder.Entity<Payments>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A384E34383D");

            entity.HasIndex(e => new { e.ReservationId, e.PaidAt }, "IX_Payments_Reservation_PaidAt");

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("TWD");
            entity.Property(e => e.PaymentMethod).HasMaxLength(100);
            entity.Property(e => e.ProviderReference).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Reservation).WithMany(p => p.Payments)
                .HasForeignKey(d => d.ReservationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Reservations");
        });

        modelBuilder.Entity<RatePlans>(entity =>
        {
            entity.HasKey(e => e.RatePlanId).HasName("PK__RatePlan__15F1691A0B85F8A1");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);

            entity.HasOne(d => d.Campground).WithMany(p => p.RatePlans)
                .HasForeignKey(d => d.CampgroundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RatePlans_Campgrounds");
        });

        modelBuilder.Entity<Rates>(entity =>
        {
            entity.HasKey(e => e.RateId).HasName("PK__Rates__58A7CF5CDA473FAB");

            entity.HasIndex(e => new { e.RatePlanId, e.FromDate, e.ToDate }, "IX_Rates_Plan_Date");

            entity.Property(e => e.MinNights).HasDefaultValue(1);
            entity.Property(e => e.PricePerNight).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.RatePlan).WithMany(p => p.Rates)
                .HasForeignKey(d => d.RatePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rates_RatePlans");

            entity.HasOne(d => d.SiteType).WithMany(p => p.Rates)
                .HasForeignKey(d => d.SiteTypeId)
                .HasConstraintName("FK_Rates_SiteTypes");
        });

        modelBuilder.Entity<ReservationItems>(entity =>
        {
            entity.HasKey(e => e.ReservationItemId).HasName("PK__Reservat__4803A1BC3008AD4A");

            entity.HasIndex(e => new { e.SiteId, e.StartDate, e.EndDate }, "IX_ReservationItems_SiteId_Start_End");

            entity.Property(e => e.LineAmount)
                .HasComputedColumnSql("([PricePerNight]*datediff(day,[StartDate],[EndDate]))", true)
                .HasColumnType("decimal(21, 2)");
            entity.Property(e => e.Nights).HasComputedColumnSql("(datediff(day,[StartDate],[EndDate]))", true);
            entity.Property(e => e.PricePerNight).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Reservation).WithMany(p => p.ReservationItems)
                .HasForeignKey(d => d.ReservationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RI_Reservations");

            entity.HasOne(d => d.Site).WithMany(p => p.ReservationItems)
                .HasForeignKey(d => d.SiteId)
                .HasConstraintName("FK_RI_Sites");

            entity.HasOne(d => d.SiteType).WithMany(p => p.ReservationItems)
                .HasForeignKey(d => d.SiteTypeId)
                .HasConstraintName("FK_RI_SiteTypes");
        });

        modelBuilder.Entity<ReservationStatuses>(entity =>
        {
            entity.HasKey(e => e.ReservationStatusId).HasName("PK__Reservat__DFC0EEAA2A345B72");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Reservations>(entity =>
        {
            entity.HasKey(e => e.ReservationId).HasName("PK__Reservat__B7EE5F2454D16EC5");

            entity.HasIndex(e => e.CustomerId, "IX_Reservations_Customer");

            entity.HasIndex(e => e.ReservationNumber, "UQ__Reservat__FAA69AEB9B0C0791").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValue("TWD");
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.ReservationNumber).HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Campground).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.CampgroundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservations_Campgrounds");

            entity.HasOne(d => d.Customer).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservations_Customers");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.Status)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservations_Status");
        });

        modelBuilder.Entity<Reviews>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Reviews__74BC79CE07764D41");

            entity.Property(e => e.Body).HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Customer).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Reviews_Campgrounds");

            entity.HasOne(d => d.Reservation).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ReservationId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Reviews_Reservations");

            entity.HasOne(d => d.Site).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.SiteId)
                .HasConstraintName("FK_Reviews_Sites");
        });

        modelBuilder.Entity<SiteAmenities>(entity =>
        {
            entity.HasKey(e => e.SiteAmenityId).HasName("PK__SiteAmen__CF0069FF54D16E95");

            entity.HasIndex(e => new { e.SiteId, e.AmenityId }, "UQ_SiteAmenity").IsUnique();

            entity.HasOne(d => d.Amenity).WithMany(p => p.SiteAmenities)
                .HasForeignKey(d => d.AmenityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiteAmenities_Amenities");

            entity.HasOne(d => d.Site).WithMany(p => p.SiteAmenities)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiteAmenities_Sites");
        });

        modelBuilder.Entity<SiteBlocks>(entity =>
        {
            entity.HasKey(e => e.SiteBlockId).HasName("PK__SiteBloc__4515623185D0C5B4");

            entity.HasIndex(e => new { e.SiteId, e.StartDate, e.EndDate }, "IX_SiteBlocks_Site_Start_End");

            entity.Property(e => e.BlockType).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Reason).HasMaxLength(1000);

            entity.HasOne(d => d.Site).WithMany(p => p.SiteBlocks)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiteBlocks_Sites");
        });

        modelBuilder.Entity<SitePhotos>(entity =>
        {
            entity.HasKey(e => e.PhotoId).HasName("PK__SitePhot__21B7B5E2DA30FF50");

            entity.Property(e => e.Caption).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.Url).HasMaxLength(1000);

            entity.HasOne(d => d.Site).WithMany(p => p.SitePhotos)
                .HasForeignKey(d => d.SiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SitePhotos_Sites");
        });

        modelBuilder.Entity<SiteTypes>(entity =>
        {
            entity.HasKey(e => e.SiteTypeId).HasName("PK__SiteType__85A71CE60627959E");

            entity.HasIndex(e => e.Code, "UQ__SiteType__A25C5AA77D163B3D").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.MaxOccupancy).HasDefaultValue(4);
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Sites>(entity =>
        {
            entity.HasKey(e => e.SiteId).HasName("PK__Sites__B9DCB963BF65B510");

            entity.HasIndex(e => new { e.CampgroundId, e.SiteTypeId }, "IX_Sites_Campground_SiteType");

            entity.HasIndex(e => new { e.CampgroundId, e.SiteNumber }, "UQ_Sites_Campground_SiteNumber").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.SiteNumber).HasMaxLength(50);

            entity.HasOne(d => d.Area).WithMany(p => p.Sites)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_Sites_Areas");

            entity.HasOne(d => d.Campground).WithMany(p => p.Sites)
                .HasForeignKey(d => d.CampgroundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sites_Campgrounds");

            entity.HasOne(d => d.SiteType).WithMany(p => p.Sites)
                .HasForeignKey(d => d.SiteTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sites_SiteTypes");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
