using AutoMapper;
using SyncloClient.Application.DTOs.Request;
using SyncloClient.Application.DTOs.Response;
using SyncloClient.Application.Interfaces;
using SyncloClient.Domain.Interfaces;
using SyncloClient.Domain.Models;

namespace SyncloClient.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IMapper _mapper;

    public AttendanceService(IAttendanceRepository attendanceRepository, IMapper mapper)
    {
        _attendanceRepository = attendanceRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AttendanceResponseDTO>> GetAllAsync()
    {
        var attendances = await _attendanceRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<AttendanceResponseDTO>>(attendances);
    }

    public async Task<AttendanceResponseDTO?> GetByIdAsync(int id)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(id);
        return attendance == null ? null : _mapper.Map<AttendanceResponseDTO>(attendance);
    }

    public async Task<IEnumerable<AttendanceResponseDTO>> GetByEmployeeIdAsync(int employeeId)
    {
        var attendances = await _attendanceRepository.GetByEmployeeIdAsync(employeeId);
        return _mapper.Map<IEnumerable<AttendanceResponseDTO>>(attendances);
    }

    public async Task<AttendanceResponseDTO> CreateAsync(AttendanceCreateRequestDTO request)
    {
        var domain = _mapper.Map<AttendanceDomain>(request);
        domain.IsActive = true;
        domain.CreatedOn = DateTime.Now;

        var result = await _attendanceRepository.AddAsync(domain);
        return _mapper.Map<AttendanceResponseDTO>(result);
    }

    public async Task<AttendanceResponseDTO> UpdateAsync(AttendanceUpdateRequestDTO request)
    {
        var domain = _mapper.Map<AttendanceDomain>(request);
        domain.UpdatedOn = DateTime.Now;

        var result = await _attendanceRepository.UpdateAsync(domain);
        return _mapper.Map<AttendanceResponseDTO>(result);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _attendanceRepository.DeleteAsync(id);
    }
}
