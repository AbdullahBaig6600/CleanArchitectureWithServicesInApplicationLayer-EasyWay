using SyncloClient.Application.DTOs.Request;
using SyncloClient.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace SyncloClient.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    /// <summary>
    /// Get all attendances
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var result = await _attendanceService.GetAllAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "Internal server error", error = ex.Message });
        }
    }

    /// <summary>
    /// Get attendance by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var result = await _attendanceService.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound(new { message = $"Attendance with ID {id} not found" });
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "Internal server error", error = ex.Message });
        }
    }

    /// <summary>
    /// Get attendances by employee ID
    /// </summary>
    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployeeId(int employeeId)
    {
        try
        {
            var result = await _attendanceService.GetByEmployeeIdAsync(employeeId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "Internal server error", error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new attendance record
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AttendanceCreateRequestDTO request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _attendanceService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.AttendanceId }, result);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "Internal server error", error = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing attendance record
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AttendanceUpdateRequestDTO request)
    {
        try
        {
            if (id != request.AttendanceId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _attendanceService.UpdateAsync(request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "Internal server error", error = ex.Message });
        }
    }

    /// <summary>
    /// Delete an attendance record (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var result = await _attendanceService.DeleteAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Attendance with ID {id} not found" });
            }
            return Ok(new { message = "Attendance deleted successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { message = "Internal server error", error = ex.Message });
        }
    }
}
