using EmployeeLeaveManagementApi.DTOs;  

namespace EmployeeLeaveManagementApi.Interface;

public interface IEmployeeRepository
{
    Task<IEnumerable<EmployeeResponseDto>> GetAllEmployees();

    Task<EmployeeResponseDto?> GetEmployeeById(int id);

    Task<EmployeeResponseDto> CreateEmployee(CreateEmployeeRequestDto dto);

    Task<EmployeeResponseDto?> UpdateEmployee(int id, UpdateEmployeeRequestDto dto);

    Task<bool> DeleteEmployee(int id);

    Task<IEnumerable<LeaveRequestResponseDto>> GetEmployeeLeaveHistory(int employeeId);

    Task<IEnumerable<EmployeeResponseDto>> GetEmployeesOnLeave();
}
