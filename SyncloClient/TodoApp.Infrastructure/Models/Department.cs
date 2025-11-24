using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("Department")]
[Index("CompanyId", Name = "IX_Department_CompanyId")]
[Index("HeadEmployeeId", Name = "IX_Department_HeadEmployeeId")]
[Index("ParentDepartmentId", Name = "IX_Department_ParentDepartmentId")]
public partial class Department
{
    [Key]
    public int DepartmentId { get; set; }

    [StringLength(255)]
    public string DepartmentName { get; set; } = null!;

    [StringLength(50)]
    public string? DepartmentCode { get; set; }

    [StringLength(50)]
    public string? DepartmentColor { get; set; }

    [StringLength(500)]
    public string? DepartmentDescription { get; set; }

    public int? ParentDepartmentId { get; set; }

    public int? HeadEmployeeId { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Departments")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Department")]
    public virtual ICollection<Designation> Designations { get; set; } = new List<Designation>();

    [InverseProperty("Department")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    [ForeignKey("HeadEmployeeId")]
    [InverseProperty("Departments")]
    public virtual Employee? HeadEmployee { get; set; }

    [InverseProperty("ParentDepartment")]
    public virtual ICollection<Department> InverseParentDepartment { get; set; } = new List<Department>();

    [ForeignKey("ParentDepartmentId")]
    [InverseProperty("InverseParentDepartment")]
    public virtual Department? ParentDepartment { get; set; }
}
