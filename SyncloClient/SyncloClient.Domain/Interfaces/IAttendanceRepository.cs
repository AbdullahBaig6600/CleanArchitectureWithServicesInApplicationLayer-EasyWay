using SyncloClient.Domain.Models;

namespace SyncloClient.Domain.Interfaces;

public interface IAttendanceRepository
{
    Task<IEnumerable<AttendanceDomain>> GetAllAsync();
    Task<AttendanceDomain?> GetByIdAsync(int id);
    Task<IEnumerable<AttendanceDomain>> GetByEmployeeIdAsync(int employeeId);
    Task<AttendanceDomain> AddAsync(AttendanceDomain attendance);
    Task<AttendanceDomain> UpdateAsync(AttendanceDomain attendance);
    Task<bool> DeleteAsync(int id);
}
