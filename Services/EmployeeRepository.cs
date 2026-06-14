using EmployeeLeaveManagementApi.Data;
using EmployeeLeaveManagementApi.DTOs;
using EmployeeLeaveManagementApi.Model;
using EmployeeLeaveManagementApi.Interface;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementApi.Services;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static EmployeeResponseDto MapEmployee(Employee employee)
    {
        return new EmployeeResponseDto
        {
            Id = employee.Id,
            FullName = employee.FullName,
            Email = employee.Email,
            Department = employee.Department,
            DateJoined = employee.DateJoined
        };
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

    public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployees()
    {   
        var employees = await _context.Employees
            .ToListAsync();

        return employees.Select(MapEmployee);
    }

    public async Task<EmployeeResponseDto?> GetEmployeeById(int id)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id);

        return employee == null
            ? null
            : MapEmployee(employee);
    }

    public async Task<EmployeeResponseDto> CreateEmployee(CreateEmployeeRequestDto dto)
    {
        var employee = new Employee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Department = dto.Department
        };

        _context.Employees.Add(employee);

        await _context.SaveChangesAsync();

        return MapEmployee(employee);
    }

    public async Task<EmployeeResponseDto?> UpdateEmployee(int id, UpdateEmployeeRequestDto dto)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return null;

        employee.FullName = dto.FullName;
        employee.Email = dto.Email;
        employee.Department = dto.Department;

        await _context.SaveChangesAsync();

        return MapEmployee(employee);
    }

    public async Task<bool> DeleteEmployee(int id)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return false;

        _context.Employees.Remove(employee);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<LeaveRequestResponseDto>> GetEmployeeLeaveHistory(int employeeId)
    {
        var leaveRequests = await _context.LeaveRequests
            .Include(l => l.Approvals)
            .Where(l => l.EmployeeId == employeeId)
            .ToListAsync();

        return leaveRequests.Select(MapLeaveRequest);
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetEmployeesOnLeave()
    {
        var today = DateTime.UtcNow.Date;

        var employees = await _context.Employees
            .Where(e => e.LeaveRequests.Any(l =>
                l.Status == "Approved" &&
                l.StartDate.Date <= today &&
                l.EndDate.Date >= today))
            .ToListAsync();

        return employees.Select(MapEmployee);
    }
}