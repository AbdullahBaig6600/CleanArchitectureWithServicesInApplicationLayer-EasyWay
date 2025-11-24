using AutoMapper;
using SyncloClient.Domain.Interfaces;
using SyncloClient.Domain.Models;
using SyncloClient.Infrastructure.Entities;
using SyncloClient.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AttendanceDbContext _context;
    private readonly IMapper _mapper;

    public AttendanceRepository(AttendanceDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AttendanceDomain>> GetAllAsync()
    {
        var attendances = await _context.Attendances
            //.Include(a => a.Employee)
            .Include(a => a.AttendanceStatus)
            .Where(a => a.IsActive == true)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AttendanceDomain>>(attendances);
    }

    public async Task<AttendanceDomain?> GetByIdAsync(int id)
    {
        var attendance = await _context.Attendances
            //.Include(a => a.Employee)
            .Include(a => a.AttendanceStatus)
            .FirstOrDefaultAsync(a => a.AttendanceId == id && a.IsActive == true);

        return attendance == null ? null : _mapper.Map<AttendanceDomain>(attendance);
    }

    public async Task<IEnumerable<AttendanceDomain>> GetByEmployeeIdAsync(int employeeId)
    {
        var attendances = await _context.Attendances
            //.Include(a => a.Employee)
            .Include(a => a.AttendanceStatus)
            .Where(a => a.EmployeeId == employeeId && a.IsActive == true)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AttendanceDomain>>(attendances);
    }

    public async Task<AttendanceDomain> AddAsync(AttendanceDomain attendance)
    {
        var entity = _mapper.Map<Attendance>(attendance);
        _context.Attendances.Add(entity);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        var result = await _context.Attendances
            //.Include(a => a.Employee)
            .Include(a => a.AttendanceStatus)
            .FirstOrDefaultAsync(a => a.AttendanceId == entity.AttendanceId && a.IsActive == true);

        return _mapper.Map<AttendanceDomain>(result!);
    }

    public async Task<AttendanceDomain> UpdateAsync(AttendanceDomain attendance)
    {
        var entity = await _context.Attendances
            .Where(a => a.AttendanceId == attendance.AttendanceId && a.IsActive == true)
            .FirstOrDefaultAsync();
        
        if (entity == null)
        {
            throw new KeyNotFoundException($"Attendance with ID {attendance.AttendanceId} not found");
        }

        // don't use automapper for updates
        //_mapper.Map(attendance, entity);

        // Update only allowed fields
        entity.CompanyId = attendance.CompanyId;
        entity.EmployeeId = attendance.EmployeeId;
        entity.AttendanceDate = attendance.AttendanceDate;
        entity.AttendanceCheckInTime = attendance.AttendanceCheckInTime;
        entity.AttendanceCheckOutTime = attendance.AttendanceCheckOutTime;
        entity.AttendanceStatusId = attendance.AttendanceStatusId;
        entity.AttendanceWorkingHours = attendance.AttendanceWorkingHours;
        entity.AttendanceIsLate = attendance.AttendanceIsLate;
        entity.AttendanceLateByMinutes = attendance.AttendanceLateByMinutes;
        entity.AttendanceNotes = attendance.AttendanceNotes;
        entity.AttendanceApprovedBy = attendance.AttendanceApprovedBy;
        entity.UpdatedOn = attendance.UpdatedOn;

        await _context.SaveChangesAsync();

        // Reload with navigation properties
        var result = await _context.Attendances
            //.Include(a => a.Employee)
            .Include(a => a.AttendanceStatus)
            .FirstOrDefaultAsync(a => a.AttendanceId == entity.AttendanceId && a.IsActive == true);

        return _mapper.Map<AttendanceDomain>(result!);
    }

    public async Task<bool> DeleteAsync(int id)
    {        
        var entity = await _context.Attendances
            .Where(a => a.AttendanceId == id && a.IsActive == true)
            .FirstOrDefaultAsync();

        if (entity == null)
        {
            return false;
        }

        // Soft delete
        entity.IsActive = false;
        entity.UpdatedOn = DateTime.Now;
        await _context.SaveChangesAsync();

        return true;
    }
}
