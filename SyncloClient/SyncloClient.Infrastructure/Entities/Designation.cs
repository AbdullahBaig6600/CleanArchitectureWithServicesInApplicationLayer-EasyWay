using System;
using System.Collections.Generic;

namespace SyncloClient.Infrastructure.Entities;

public partial class Designation
{
    public int DesignationId { get; set; }

    public string DesignationName { get; set; } = null!;

    public string? DesignationCode { get; set; }

    public int? DepartmentId { get; set; }

    public int? GradeId { get; set; }

    public string? DesignationDescription { get; set; }

    public string? DesignationLevel { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
