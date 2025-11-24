namespace SyncloClient.Application.DTOs.Request;

public class AttendanceCreateRequestDTO
{
    public int EmployeeId { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public DateTime? AttendanceCheckInTime { get; set; }
    public DateTime? AttendanceCheckOutTime { get; set; }
    public int? AttendanceStatusId { get; set; }
    public int? AttendanceWorkingHours { get; set; }
    public bool? AttendanceIsLate { get; set; }
    public int? AttendanceLateByMinutes { get; set; }
    public string? AttendanceNotes { get; set; }
    public int CompanyId { get; set; }
}
