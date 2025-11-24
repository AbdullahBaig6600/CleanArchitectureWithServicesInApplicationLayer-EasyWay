using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncloClient.Infrastructure.Entities;

public partial class Attendance
{
    public int AttendanceId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public DateTime? AttendanceCheckInTime { get; set; }

    public DateTime? AttendanceCheckOutTime { get; set; }

    public int? AttendanceStatusId { get; set; }

    public int? AttendanceWorkingHours { get; set; }

    public bool? AttendanceIsLate { get; set; }

    public int? AttendanceLateByMinutes { get; set; }

    public string? AttendanceNotes { get; set; }

    public int? AttendanceApprovedBy { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [ForeignKey(nameof(EmployeeId))]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey(nameof(AttendanceStatusId))]
    public virtual AttendanceStatus AttendanceStatus { get; set; } = null!;

    [ForeignKey(nameof(CompanyId))]
    public virtual Company Company { get; set; } = null!;
}
