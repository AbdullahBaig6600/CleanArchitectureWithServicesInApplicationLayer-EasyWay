using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("Shift")]
[Index("CompanyId", Name = "IX_Shift_CompanyId")]
[Index("ShiftTypeId", Name = "IX_Shift_ShiftTypeId")]
public partial class Shift
{
    [Key]
    public int ShiftId { get; set; }

    [StringLength(255)]
    public string ShiftName { get; set; } = null!;

    [StringLength(50)]
    public string? ShiftCode { get; set; }

    public int ShiftTypeId { get; set; }

    [StringLength(10)]
    public string ShiftStartTime { get; set; } = null!;

    [StringLength(10)]
    public string ShiftEndTime { get; set; } = null!;

    public string? ShiftOffDays { get; set; }

    public string? ShiftMonthlyOffRule { get; set; }

    public int? ShiftGracePeriodMinutes { get; set; }

    public int? ShiftEarlyCheckoutThresholdMinutes { get; set; }

    public string? ShiftHalfDayRules { get; set; }

    public string? ShiftBreaks { get; set; }

    public string? ShiftWorkingDays { get; set; }

    public int? ShiftBreakDurationMinutes { get; set; }

    [StringLength(500)]
    public string? ShiftNotes { get; set; }

    public int? ShiftAssignedEmployeeCount { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Shifts")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Shift")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    [ForeignKey("ShiftTypeId")]
    [InverseProperty("Shifts")]
    public virtual ShiftType ShiftType { get; set; } = null!;
}
