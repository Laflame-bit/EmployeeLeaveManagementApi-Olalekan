using EmployeeLeaveManagementApi.DTOs;
using EmployeeLeaveManagementApi.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeavesController : ControllerBase
{
    private readonly ILeaveRepository _leaveRepository;

    public LeavesController(
        ILeaveRepository leaveRepository)
    {
        _leaveRepository = leaveRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllLeaves()
    {
        var leaves =
            await _leaveRepository.GetAllLeaveRequests();

        return Ok(leaves);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult>
        GetLeaveById(int id)
    {
        var leave =
            await _leaveRepository
                .GetLeaveRequestById(id);

        if (leave == null)
            return NotFound();

        return Ok(leave);
    }

    [HttpPost]
    public async Task<IActionResult>
        SubmitLeaveRequest(
            SubmitLeaveRequestDto dto)
    {
        var leave =
            await _leaveRepository
                .SubmitLeaveRequest(dto);

        return Ok(leave);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult>
        UpdateLeaveRequest(
            int id,
            SubmitLeaveRequestDto dto)
    {
        var leave =
            await _leaveRepository
                .UpdateLeaveRequest(id, dto);

        if (leave == null)
            return NotFound();

        return Ok(leave);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult>
        DeleteLeaveRequest(int id)
    {
        var deleted =
            await _leaveRepository
                .DeleteLeaveRequest(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpPost("approve/{id}")]
    public async Task<IActionResult>
        ApproveLeave(
            int id,
            LeaveActionRequestDto dto)
    {
        var result =
            await _leaveRepository
                .ApproveLeave(id, dto);

        return Ok(result);
    }

    [HttpPost("reject/{id}")]
    public async Task<IActionResult>
        RejectLeave(
            int id,
            LeaveActionRequestDto dto)
    {
        var result =
            await _leaveRepository
                .RejectLeave(id, dto);

        return Ok(result);
    }

    [HttpGet("statistics")]
    public async Task<IActionResult>
        GetStatistics()
    {
        var stats =
            await _leaveRepository
                .GetLeaveStatistics();

        return Ok(stats);
    }

    [HttpGet("status/{status}")]
    public async Task<IActionResult>
        GetByStatus(string status)
    {
        var leaves =
            await _leaveRepository
                .FilterLeaveRequestsByStatus(status);

        return Ok(leaves);
    }
}