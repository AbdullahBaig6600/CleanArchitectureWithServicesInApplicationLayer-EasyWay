namespace SyncloClient.Application.DTOs.Request;

public class AttendanceUpdateRequestDTO
{
    public int AttendanceId { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public string? AttendanceCheckInTime { get; set; }
    public string? AttendanceCheckOutTime { get; set; }
    public int? AttendanceStatusId { get; set; }
    public decimal? AttendanceWorkingHours { get; set; }
    public bool? AttendanceIsLate { get; set; }
    public int? AttendanceLateByMinutes { get; set; }
    public string? AttendanceNotes { get; set; }
    public int? AttendanceApprovedBy { get; set; }
    public int CompanyId { get; set; }
}
