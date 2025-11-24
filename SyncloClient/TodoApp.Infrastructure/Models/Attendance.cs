using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("Attendance")]
[Index("AttendanceApprovedBy", Name = "IX_Attendance_AttendanceApprovedBy")]
[Index("AttendanceStatusId", Name = "IX_Attendance_AttendanceStatusId")]
[Index("CompanyId", Name = "IX_Attendance_CompanyId")]
[Index("EmployeeId", Name = "IX_Attendance_EmployeeId")]
public partial class Attendance
{
    [Key]
    public int AttendanceId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    [StringLength(10)]
    public string? AttendanceCheckInTime { get; set; }

    [StringLength(10)]
    public string? AttendanceCheckOutTime { get; set; }

    public int? AttendanceStatusId { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? AttendanceWorkingHours { get; set; }

    public bool? AttendanceIsLate { get; set; }

    public int? AttendanceLateByMinutes { get; set; }

    [StringLength(1000)]
    public string? AttendanceNotes { get; set; }

    public int? AttendanceApprovedBy { get; set; }

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [ForeignKey("AttendanceApprovedBy")]
    [InverseProperty("AttendanceAttendanceApprovedByNavigations")]
    public virtual Employee? AttendanceApprovedByNavigation { get; set; }

    [ForeignKey("AttendanceStatusId")]
    [InverseProperty("Attendances")]
    public virtual AttendanceStatus? AttendanceStatus { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Attendances")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("AttendanceEmployees")]
    public virtual Employee Employee { get; set; } = null!;
}
