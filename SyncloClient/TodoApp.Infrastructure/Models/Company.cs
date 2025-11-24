using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("Company")]
public partial class Company
{
    [Key]
    public int CompanyId { get; set; }

    [StringLength(255)]
    public string CompanyName { get; set; } = null!;

    [StringLength(50)]
    public string? CompanyShortCode { get; set; }

    [StringLength(100)]
    public string? CompanyCountry { get; set; }

    [StringLength(100)]
    public string? CompanyCity { get; set; }

    [StringLength(500)]
    public string? CompanyAddress { get; set; }

    [StringLength(255)]
    public string? CompanyWebsite { get; set; }

    [StringLength(500)]
    public string? CompanyLogoUrl { get; set; }

    [StringLength(255)]
    public string? CompanyOfficialEmail { get; set; }

    [StringLength(50)]
    public string? CompanyOfficialPhone { get; set; }

    [StringLength(100)]
    public string? CompanyIndustry { get; set; }

    [StringLength(255)]
    public string? CompanyContactPersonName { get; set; }

    [StringLength(50)]
    public string? CompanyContactPersonPhone { get; set; }

    [StringLength(255)]
    public string? CompanyContactPersonEmail { get; set; }

    [StringLength(255)]
    public string? CompanyContactPersonDesignation { get; set; }

    [StringLength(10)]
    public string? CompanyCurrency { get; set; }

    [StringLength(100)]
    public string? CompanyTimezone { get; set; }

    [StringLength(100)]
    public string? CompanyTheme { get; set; }

    public string? CompanyLocations { get; set; }

    public string? CompanyProbationConfig { get; set; }

    public string? CompanyShowCauseConfig { get; set; }

    public string? CompanyAttendanceConfig { get; set; }

    public bool CompanySetupCompleted { get; set; }

    public bool CompanyGradeDecisionMade { get; set; }

    public bool CompanyGradeSystemEnabled { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [InverseProperty("Company")]
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    [InverseProperty("Company")]
    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    [InverseProperty("Company")]
    public virtual ICollection<Designation> Designations { get; set; } = new List<Designation>();

    [InverseProperty("Company")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    [InverseProperty("Company")]
    public virtual ICollection<Shift> Shifts { get; set; } = new List<Shift>();
}
