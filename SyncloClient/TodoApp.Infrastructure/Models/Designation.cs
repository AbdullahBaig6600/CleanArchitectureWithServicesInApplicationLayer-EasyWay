using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("Designation")]
[Index("CompanyId", Name = "IX_Designation_CompanyId")]
[Index("DepartmentId", Name = "IX_Designation_DepartmentId")]
public partial class Designation
{
    [Key]
    public int DesignationId { get; set; }

    [StringLength(255)]
    public string DesignationName { get; set; } = null!;

    [StringLength(50)]
    public string? DesignationCode { get; set; }

    public int? DepartmentId { get; set; }

    public int? GradeId { get; set; }

    [StringLength(500)]
    public string? DesignationDescription { get; set; }

    [StringLength(50)]
    public string? DesignationLevel { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Designations")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("Designations")]
    public virtual Department? Department { get; set; }

    [InverseProperty("Designation")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
