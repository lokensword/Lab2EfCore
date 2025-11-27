using System;
using System.Collections.Generic;
using Lab2EfCore.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab2EfCore.Data;

public partial class ServiceCentersDbContext : DbContext
{
    public ServiceCentersDbContext()
    {
    }

    public ServiceCentersDbContext(DbContextOptions<ServiceCentersDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<Center> Centers { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Master> Masters { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Specialization> Specializations { get; set; }

    public virtual DbSet<VAppointmentDetail> VAppointmentDetails { get; set; }

    public virtual DbSet<VCenterRating> VCenterRatings { get; set; }

    public virtual DbSet<VMasterRevenueStat> VMasterRevenueStats { get; set; }

    public virtual DbSet<WorkSchedule> WorkSchedules { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-6C90S5M\\SQLEXPRESS;Database=ServiceCentersDB;User Id=admin2;Password=Niggers1488!;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__8ECDFCA23C54A6C2");

            entity.Property(e => e.AppointmentId).HasColumnName("AppointmentID");
            entity.Property(e => e.AppointmentTime).HasPrecision(0);
            entity.Property(e => e.CenterId).HasColumnName("CenterID");
            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.DeviceModel).HasMaxLength(100);
            entity.Property(e => e.DeviceType).HasMaxLength(100);
            entity.Property(e => e.MasterId).HasColumnName("MasterID");
            entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Запланирована");

            entity.HasOne(d => d.Center).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.CenterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Centers");

            entity.HasOne(d => d.Client).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK_App_Clients");

            entity.HasOne(d => d.Master).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.MasterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Masters");

            entity.HasOne(d => d.Service).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_App_Services");
        });

        modelBuilder.Entity<Center>(entity =>
        {
            entity.HasKey(e => e.CenterId).HasName("PK__Centers__398FC7D723E567EE");

            entity.Property(e => e.CenterId).HasColumnName("CenterID");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Phone).HasMaxLength(20);

            entity.HasMany(d => d.Specializations).WithMany(p => p.Centers)
                .UsingEntity<Dictionary<string, object>>(
                    "CenterSpecialization",
                    r => r.HasOne<Specialization>().WithMany()
                        .HasForeignKey("SpecializationId")
                        .HasConstraintName("FK_CS_Specs"),
                    l => l.HasOne<Center>().WithMany()
                        .HasForeignKey("CenterId")
                        .HasConstraintName("FK_CS_Centers"),
                    j =>
                    {
                        j.HasKey("CenterId", "SpecializationId").HasName("PK__CenterSp__DC0F5A53EF660801");
                        j.ToTable("CenterSpecializations");
                        j.IndexerProperty<int>("CenterId").HasColumnName("CenterID");
                        j.IndexerProperty<int>("SpecializationId").HasColumnName("SpecializationID");
                    });
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PK__Clients__E67E1A0494B8B710");

            entity.Property(e => e.ClientId).HasColumnName("ClientID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<Master>(entity =>
        {
            entity.HasKey(e => e.MasterId).HasName("PK__Masters__F6B782C498036639");

            entity.Property(e => e.MasterId).HasColumnName("MasterID");
            entity.Property(e => e.CenterId).HasColumnName("CenterID");
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.SpecializationId).HasColumnName("SpecializationID");

            entity.HasOne(d => d.Center).WithMany(p => p.Masters)
                .HasForeignKey(d => d.CenterId)
                .HasConstraintName("FK_Masters_Centers");

            entity.HasOne(d => d.Specialization).WithMany(p => p.Masters)
                .HasForeignKey(d => d.SpecializationId)
                .HasConstraintName("FK_Masters_Specs");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Reviews__74BC79AE41179EE1");

            entity.Property(e => e.ReviewId).HasColumnName("ReviewID");
            entity.Property(e => e.AppointmentId).HasColumnName("AppointmentID");
            entity.Property(e => e.Comment).HasMaxLength(500);

            entity.HasOne(d => d.Appointment).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.AppointmentId)
                .HasConstraintName("FK_Reviews_App");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__Services__C51BB0EA747AFFB1");

            entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            entity.Property(e => e.CenterId).HasColumnName("CenterID");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.DurationMinutes).HasDefaultValue(60);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Center).WithMany(p => p.Services)
                .HasForeignKey(d => d.CenterId)
                .HasConstraintName("FK_Services_Centers");
        });

        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.HasKey(e => e.SpecializationId).HasName("PK__Speciali__5809D84F60AFDBBB");

            entity.Property(e => e.SpecializationId).HasColumnName("SpecializationID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<VAppointmentDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_AppointmentDetails");

            entity.Property(e => e.AppointmentId).HasColumnName("AppointmentID");
            entity.Property(e => e.CarBrand).HasMaxLength(100);
            entity.Property(e => e.CarModel).HasMaxLength(100);
            entity.Property(e => e.CenterName).HasMaxLength(150);
            entity.Property(e => e.ClientName).HasMaxLength(150);
            entity.Property(e => e.ClientPhone).HasMaxLength(20);
            entity.Property(e => e.MasterName).HasMaxLength(150);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ServiceName).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<VCenterRating>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CenterRatings");

            entity.Property(e => e.AverageRating).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.CenterName).HasMaxLength(150);
        });

        modelBuilder.Entity<VMasterRevenueStat>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MasterRevenueStats");

            entity.Property(e => e.CenterName).HasMaxLength(150);
            entity.Property(e => e.MasterName).HasMaxLength(150);
            entity.Property(e => e.TotalRevenue).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<WorkSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__WorkSche__9C8A5B69ACCE6D34");

            entity.ToTable("WorkSchedule");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.EndTime).HasPrecision(0);
            entity.Property(e => e.MasterId).HasColumnName("MasterID");
            entity.Property(e => e.StartTime).HasPrecision(0);

            entity.HasOne(d => d.Master).WithMany(p => p.WorkSchedules)
                .HasForeignKey(d => d.MasterId)
                .HasConstraintName("FK_WorkSchedule_Masters");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
