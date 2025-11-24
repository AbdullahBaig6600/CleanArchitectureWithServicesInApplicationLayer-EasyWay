using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("Employee")]
[Index("CompanyId", Name = "IX_Employee_CompanyId")]
[Index("DepartmentId", Name = "IX_Employee_DepartmentId")]
[Index("DesignationId", Name = "IX_Employee_DesignationId")]
[Index("ReportingManagerId", Name = "IX_Employee_ReportingManagerId")]
[Index("ShiftId", Name = "IX_Employee_ShiftId")]
public partial class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [StringLength(50)]
    public string? EmployeeCode { get; set; }

    [StringLength(255)]
    public string EmployeeFirstName { get; set; } = null!;

    [StringLength(255)]
    public string EmployeeLastName { get; set; } = null!;

    [StringLength(255)]
    public string EmployeeEmail { get; set; } = null!;

    [StringLength(50)]
    public string? EmployeePhone { get; set; }

    [StringLength(50)]
    public string? EmployeePhoneCountry { get; set; }

    public DateTime? EmployeeDateOfBirth { get; set; }

    [StringLength(20)]
    public string? EmployeeGender { get; set; }

    [StringLength(50)]
    public string? EmployeeCnicPassport { get; set; }

    [StringLength(100)]
    public string? EmployeeNationality { get; set; }

    [StringLength(20)]
    public string? EmployeeMaritalStatus { get; set; }

    [StringLength(50)]
    public string? EmployeeReligion { get; set; }

    public string? EmployeeCurrentAddress { get; set; }

    public string? EmployeePermanentAddress { get; set; }

    public int? DepartmentId { get; set; }

    public int? DesignationId { get; set; }

    public int? GradeId { get; set; }

    public int? ReportingManagerId { get; set; }

    public DateTime? EmployeeDateOfJoining { get; set; }

    [StringLength(50)]
    public string? EmploymentType { get; set; }

    [StringLength(50)]
    public string? EmployeeStatus { get; set; }

    [StringLength(20)]
    public string? EmployeeProbationPeriodMonths { get; set; }

    public DateTime? EmployeeProbationEndDate { get; set; }

    public int? ShiftId { get; set; }

    [StringLength(100)]
    public string? EmployeeCity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? EmployeeSalary { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? EmployeeBasicSalary { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? EmployeeGrossSalary { get; set; }

    [StringLength(20)]
    public string? EmployeeSalaryFrequency { get; set; }

    public string? EmployeeAllowances { get; set; }

    public string? EmployeeBenefits { get; set; }

    public string? EmployeeBankDetails { get; set; }

    public string? EmployeeFamilyMembers { get; set; }

    public string? EmployeeEmergencyContacts { get; set; }

    [StringLength(255)]
    public string? EmployeeEmergencyContactName { get; set; }

    [StringLength(50)]
    public string? EmployeeEmergencyContactPhone { get; set; }

    public string? EmployeeAcademicDetails { get; set; }

    public string? EmployeeWorkExperience { get; set; }

    public string? EmployeeDocuments { get; set; }

    [StringLength(255)]
    public string? EmployeeWorkEmail { get; set; }

    [StringLength(255)]
    public string? EmployeeUsername { get; set; }

    [StringLength(500)]
    public string? EmployeeProfilePictureUrl { get; set; }

    public DateTime? EmployeeResignationDate { get; set; }

    public DateTime? EmployeeLastWorkingDate { get; set; }

    public bool? EmployeeProfileCompleted { get; set; }

    public DateTime? EmployeeProfileCompletionDate { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [InverseProperty("AttendanceApprovedByNavigation")]
    public virtual ICollection<Attendance> AttendanceAttendanceApprovedByNavigations { get; set; } = new List<Attendance>();

    [InverseProperty("Employee")]
    public virtual ICollection<Attendance> AttendanceEmployees { get; set; } = new List<Attendance>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Employees")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("Employees")]
    public virtual Department? Department { get; set; }

    [InverseProperty("HeadEmployee")]
    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    [ForeignKey("DesignationId")]
    [InverseProperty("Employees")]
    public virtual Designation? Designation { get; set; }

    [InverseProperty("ReportingManager")]
    public virtual ICollection<Employee> InverseReportingManager { get; set; } = new List<Employee>();

    [ForeignKey("ReportingManagerId")]
    [InverseProperty("InverseReportingManager")]
    public virtual Employee? ReportingManager { get; set; }

    [ForeignKey("ShiftId")]
    [InverseProperty("Employees")]
    public virtual Shift? Shift { get; set; }
}
