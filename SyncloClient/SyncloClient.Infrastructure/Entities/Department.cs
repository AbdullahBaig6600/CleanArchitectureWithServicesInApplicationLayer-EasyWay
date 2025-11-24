using System;
using System.Collections.Generic;

namespace SyncloClient.Infrastructure.Entities;

public partial class Department
{
    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = null!;

    public string? DepartmentCode { get; set; }

    public string? DepartmentColor { get; set; }

    public string? DepartmentDescription { get; set; }

    public int? ParentDepartmentId { get; set; }

    public int? HeadEmployeeId { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
