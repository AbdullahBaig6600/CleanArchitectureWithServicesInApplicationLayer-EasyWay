using SyncloClient.Application.DTOs.Request;
using SyncloClient.Application.DTOs.Response;

namespace SyncloClient.Application.Interfaces;

public interface IAttendanceService
{
    Task<IEnumerable<AttendanceResponseDTO>> GetAllAsync();
    Task<AttendanceResponseDTO?> GetByIdAsync(int id);
    Task<IEnumerable<AttendanceResponseDTO>> GetByEmployeeIdAsync(int employeeId);
    Task<AttendanceResponseDTO> CreateAsync(AttendanceCreateRequestDTO request);
    Task<AttendanceResponseDTO> UpdateAsync(AttendanceUpdateRequestDTO request);
    Task<bool> DeleteAsync(int id);
}
