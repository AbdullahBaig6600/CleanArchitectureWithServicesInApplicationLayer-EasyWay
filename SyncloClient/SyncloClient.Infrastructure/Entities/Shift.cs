using System;
using System.Collections.Generic;

namespace SyncloClient.Infrastructure.Entities;

public partial class Shift
{
    public int ShiftId { get; set; }

    public string ShiftName { get; set; } = null!;

    public string? ShiftCode { get; set; }

    public int ShiftTypeId { get; set; }

    public string ShiftStartTime { get; set; } = null!;

    public string ShiftEndTime { get; set; } = null!;

    public string? ShiftOffDays { get; set; }

    public string? ShiftMonthlyOffRule { get; set; }

    public int? ShiftGracePeriodMinutes { get; set; }

    public int? ShiftEarlyCheckoutThresholdMinutes { get; set; }

    public string? ShiftHalfDayRules { get; set; }

    public string? ShiftBreaks { get; set; }

    public string? ShiftWorkingDays { get; set; }

    public int? ShiftBreakDurationMinutes { get; set; }

    public string? ShiftNotes { get; set; }

    public int? ShiftAssignedEmployeeCount { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
