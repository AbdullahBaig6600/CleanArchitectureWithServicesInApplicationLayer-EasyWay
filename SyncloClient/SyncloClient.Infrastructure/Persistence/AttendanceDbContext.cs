using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SyncloClient.Infrastructure.Entities;

namespace SyncloClient.Infrastructure.Persistence;

public partial class AttendanceDbContext : DbContext
{
    public AttendanceDbContext()
    {
    }

    public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AttendanceStatus> AttendanceStatuses { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Designation> Designations { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<ShiftType> ShiftTypes { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=localhost;Database=TestSyncloClient;User Id=sa;Password=Xotillweoverdose1*;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK__Attendan__8B69261C656A9202");

            entity.ToTable("Attendance");

            entity.Property(e => e.AttendanceCheckInTime).HasColumnType("datetime");
            entity.Property(e => e.AttendanceCheckOutTime).HasColumnType("datetime");
            entity.Property(e => e.AttendanceNotes).HasMaxLength(1000);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<AttendanceStatus>(entity =>
        {
            entity.HasKey(e => e.AttendanceStatusId).HasName("PK__Attendan__7696A73531960537");

            entity.ToTable("AttendanceStatus");

            entity.Property(e => e.AttendanceStatusName).HasMaxLength(50);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__Company__2D971CAC4505023E");

            entity.ToTable("Company");

            entity.Property(e => e.CompanyAddress).HasMaxLength(500);
            entity.Property(e => e.CompanyCity).HasMaxLength(100);
            entity.Property(e => e.CompanyContactPersonDesignation).HasMaxLength(255);
            entity.Property(e => e.CompanyContactPersonEmail).HasMaxLength(255);
            entity.Property(e => e.CompanyContactPersonName).HasMaxLength(255);
            entity.Property(e => e.CompanyContactPersonPhone).HasMaxLength(50);
            entity.Property(e => e.CompanyCountry).HasMaxLength(100);
            entity.Property(e => e.CompanyCurrency).HasMaxLength(10);
            entity.Property(e => e.CompanyIndustry).HasMaxLength(100);
            entity.Property(e => e.CompanyLogoUrl).HasMaxLength(500);
            entity.Property(e => e.CompanyName).HasMaxLength(255);
            entity.Property(e => e.CompanyOfficialEmail).HasMaxLength(255);
            entity.Property(e => e.CompanyOfficialPhone).HasMaxLength(50);
            entity.Property(e => e.CompanyShortCode).HasMaxLength(50);
            entity.Property(e => e.CompanyTheme).HasMaxLength(100);
            entity.Property(e => e.CompanyTimezone).HasMaxLength(100);
            entity.Property(e => e.CompanyWebsite).HasMaxLength(255);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BEDC5B91F60");

            entity.ToTable("Department");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DepartmentCode).HasMaxLength(50);
            entity.Property(e => e.DepartmentColor).HasMaxLength(50);
            entity.Property(e => e.DepartmentDescription).HasMaxLength(500);
            entity.Property(e => e.DepartmentName).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.HasKey(e => e.DesignationId).HasName("PK__Designat__BABD60DEE6C0F5DA");

            entity.ToTable("Designation");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DesignationCode).HasMaxLength(50);
            entity.Property(e => e.DesignationDescription).HasMaxLength(500);
            entity.Property(e => e.DesignationLevel).HasMaxLength(50);
            entity.Property(e => e.DesignationName).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F117DFABBAB");

            entity.ToTable("Employee");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.EmployeeBasicSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmployeeCity).HasMaxLength(100);
            entity.Property(e => e.EmployeeCnicPassport).HasMaxLength(50);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.EmployeeEmail).HasMaxLength(255);
            entity.Property(e => e.EmployeeEmergencyContactName).HasMaxLength(255);
            entity.Property(e => e.EmployeeEmergencyContactPhone).HasMaxLength(50);
            entity.Property(e => e.EmployeeFirstName).HasMaxLength(255);
            entity.Property(e => e.EmployeeGender).HasMaxLength(20);
            entity.Property(e => e.EmployeeGrossSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmployeeLastName).HasMaxLength(255);
            entity.Property(e => e.EmployeeMaritalStatus).HasMaxLength(20);
            entity.Property(e => e.EmployeeNationality).HasMaxLength(100);
            entity.Property(e => e.EmployeePhone).HasMaxLength(50);
            entity.Property(e => e.EmployeePhoneCountry).HasMaxLength(50);
            entity.Property(e => e.EmployeeProbationPeriodMonths).HasMaxLength(20);
            entity.Property(e => e.EmployeeProfilePictureUrl).HasMaxLength(500);
            entity.Property(e => e.EmployeeReligion).HasMaxLength(50);
            entity.Property(e => e.EmployeeSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmployeeSalaryFrequency).HasMaxLength(20);
            entity.Property(e => e.EmployeeStatus).HasMaxLength(50);
            entity.Property(e => e.EmployeeUsername).HasMaxLength(255);
            entity.Property(e => e.EmployeeWorkEmail).HasMaxLength(255);
            entity.Property(e => e.EmploymentType).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("PK__Shift__C0A838818E683D87");

            entity.ToTable("Shift");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftCode).HasMaxLength(50);
            entity.Property(e => e.ShiftEndTime).HasMaxLength(10);
            entity.Property(e => e.ShiftName).HasMaxLength(255);
            entity.Property(e => e.ShiftNotes).HasMaxLength(500);
            entity.Property(e => e.ShiftStartTime).HasMaxLength(10);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<ShiftType>(entity =>
        {
            entity.HasKey(e => e.ShiftTypeId).HasName("PK__ShiftTyp__DCFDEDA9FA636127");

            entity.ToTable("ShiftType");

            entity.Property(e => e.ShiftTypeName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
