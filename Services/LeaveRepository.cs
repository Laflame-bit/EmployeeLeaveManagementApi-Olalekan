using EmployeeLeaveManagementApi.Data;
using EmployeeLeaveManagementApi.DTOs;
using EmployeeLeaveManagementApi.Model;
using EmployeeLeaveManagementApi.Interface;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementApi.Services;

public class LeaveRepository : ILeaveRepository
{
    private readonly ApplicationDbContext _context;

    public LeaveRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static LeaveApprovalResponseDto MapApproval(
        LeaveApproval approval)
    {
        return new LeaveApprovalResponseDto
        {
            Id = approval.Id,
            ApproverId = approval.ApproverId,
            Action = approval.Action,
            Reason = approval.Reason,
            DateActed = approval.DateActed
        };
    }

    private static LeaveRequestResponseDto MapLeaveRequest(
        LeaveRequest leaveRequest)
    {
        return new LeaveRequestResponseDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            LeaveType = leaveRequest.LeaveType,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status,
            DateCreated = leaveRequest.DateCreated,

            Approvals = leaveRequest.Approvals
                .Select(MapApproval)
                .ToList()
        };
    }

    public async Task<IEnumerable<LeaveRequestResponseDto>> GetAllLeaveRequests()
    {
        var leaveRequests = await _context.LeaveRequests
            .Include(l => l.Approvals)
            .ToListAsync();

        return leaveRequests.Select(MapLeaveRequest);
    }

    public async Task<LeaveRequestResponseDto?> GetLeaveRequestById(int id)
    {
        var leaveRequest = await _context.LeaveRequests
            .Include(l => l.Approvals)
            .FirstOrDefaultAsync(l => l.Id == id);

        return leaveRequest == null
            ? null
            : MapLeaveRequest(leaveRequest);
    }

    public async Task<LeaveRequestResponseDto> SubmitLeaveRequest(SubmitLeaveRequestDto dto)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == dto.EmployeeId);

        if (employee == null)
            throw new Exception("Employee not found.");

        if (dto.StartDate > dto.EndDate)
            throw new Exception(
                "Start date cannot be after end date.");

        var hasOverlap = await _context.LeaveRequests
            .AnyAsync(l =>
                l.EmployeeId == dto.EmployeeId &&
                dto.StartDate <= l.EndDate &&
                dto.EndDate >= l.StartDate);

        if (hasOverlap)
            throw new Exception(
                "Employee already has an overlapping leave request.");

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = dto.EmployeeId,
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason,
            Status = "Pending"
        };

        _context.LeaveRequests.Add(leaveRequest);

        await _context.SaveChangesAsync();

        return MapLeaveRequest(leaveRequest);
    }

    public async Task<LeaveRequestResponseDto?> UpdateLeaveRequest(int id, SubmitLeaveRequestDto dto)
    {
        var leaveRequest = await _context.LeaveRequests
            .Include(l => l.Approvals)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (leaveRequest == null)
            return null;

        if (dto.StartDate > dto.EndDate)
            throw new Exception(
                "Start date cannot be after end date.");

        var hasOverlap = await _context.LeaveRequests
            .AnyAsync(l =>
                l.Id != id &&
                l.EmployeeId == dto.EmployeeId &&
                dto.StartDate <= l.EndDate &&
                dto.EndDate >= l.StartDate);

        if (hasOverlap)
            throw new Exception(
                "Employee already has an overlapping leave request.");

        leaveRequest.EmployeeId = dto.EmployeeId;
        leaveRequest.LeaveType = dto.LeaveType;
        leaveRequest.StartDate = dto.StartDate;
        leaveRequest.EndDate = dto.EndDate;
        leaveRequest.Reason = dto.Reason;

        await _context.SaveChangesAsync();

        return MapLeaveRequest(leaveRequest);
    }

    public async Task<bool> DeleteLeaveRequest(int id)
    {
        var leaveRequest = await _context.LeaveRequests
            .FirstOrDefaultAsync(l => l.Id == id);

        if (leaveRequest == null)
            return false;

        _context.LeaveRequests.Remove(leaveRequest);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<string> ApproveLeave(int leaveRequestId, LeaveActionRequestDto dto)
    {
        var leaveRequest = await _context.LeaveRequests
            .Include(l => l.Approvals)
            .FirstOrDefaultAsync(l => l.Id == leaveRequestId);

        if (leaveRequest == null)
            throw new Exception("Leave request not found.");

        if (leaveRequest.EmployeeId == dto.ApproverId)
            throw new Exception(
                "Employees cannot approve their own leave request.");

        if (leaveRequest.Status == "Approved")
            throw new Exception(
                "Leave request is already approved.");

        if (leaveRequest.Status == "Rejected")
            throw new Exception(
                "Leave request has already been rejected.");

        var alreadyApproved = leaveRequest.Approvals
            .Any(a => a.ApproverId == dto.ApproverId);

        if (alreadyApproved)
            throw new Exception(
                "Approver has already acted on this request.");

        leaveRequest.Approvals.Add(new LeaveApproval
        {
            ApproverId = dto.ApproverId,
            Action = "Approved"
        });

        var approvalCount = leaveRequest.Approvals
            .Count(a => a.Action == "Approved");

        leaveRequest.Status =
            approvalCount >= 2
                ? "Approved"
                : "Processing";

        await _context.SaveChangesAsync();

        return leaveRequest.Status;
    }

    public async Task<string> RejectLeave(int leaveRequestId, LeaveActionRequestDto dto)
    {
        var leaveRequest = await _context.LeaveRequests
            .Include(l => l.Approvals)
            .FirstOrDefaultAsync(l => l.Id == leaveRequestId);

        if (leaveRequest == null)
            throw new Exception("Leave request not found.");

        if (leaveRequest.EmployeeId == dto.ApproverId)
            throw new Exception(
                "Employees cannot reject their own leave request.");

        if (string.IsNullOrWhiteSpace(dto.Reason))
            throw new Exception(
                "Reason is required when rejecting.");

        var alreadyActed = leaveRequest.Approvals
            .Any(a => a.ApproverId == dto.ApproverId);

        if (alreadyActed)
            throw new Exception(
                "Approver has already acted on this request.");

        leaveRequest.Approvals.Add(new LeaveApproval
        {
            ApproverId = dto.ApproverId,
            Action = "Rejected",
            Reason = dto.Reason
        });

        leaveRequest.Status = "Rejected";

        await _context.SaveChangesAsync();

        return leaveRequest.Status;
    }

    public async Task<IEnumerable<LeaveRequestResponseDto>> FilterLeaveRequestsByStatus(string status)
    {
        var leaveRequests = await _context.LeaveRequests
            .Include(l => l.Approvals)
            .Where(l => l.Status.ToLower() == status.ToLower())
            .ToListAsync();

        return leaveRequests.Select(MapLeaveRequest);
    }

    public async Task<object> GetLeaveStatistics()
    {
        var total = await _context.LeaveRequests.CountAsync();

        var pending = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Pending");

        var processing = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Processing");

        var approved = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Approved");

        var rejected = await _context.LeaveRequests
            .CountAsync(l => l.Status == "Rejected");

        return new
        {
            TotalRequests = total,
            Pending = pending,
            Processing = processing,
            Approved = approved,
            Rejected = rejected
        };
    }
}