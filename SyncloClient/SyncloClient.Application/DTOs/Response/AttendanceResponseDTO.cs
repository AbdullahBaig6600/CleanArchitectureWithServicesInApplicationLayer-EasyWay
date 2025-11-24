namespace SyncloClient.Application.DTOs.Response;

public class AttendanceResponseDTO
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

    // Navigation properties for response
    public string? EmployeeFirstName { get; set; }
    public string? EmployeeLastName { get; set; }
    public string? EmployeeEmail { get; set; }
    public string? AttendanceStatusName { get; set; }
}
