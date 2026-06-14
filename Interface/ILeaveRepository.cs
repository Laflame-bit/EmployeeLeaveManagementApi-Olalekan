using EmployeeLeaveManagementApi.DTOs;  

namespace EmployeeLeaveManagementApi.Interface;

public interface ILeaveRepository
{
    Task<IEnumerable<LeaveRequestResponseDto>> GetAllLeaveRequests();

    Task<LeaveRequestResponseDto?> GetLeaveRequestById(int id);

    Task<LeaveRequestResponseDto> SubmitLeaveRequest(SubmitLeaveRequestDto dto);

    Task<LeaveRequestResponseDto?> UpdateLeaveRequest(int id, SubmitLeaveRequestDto dto);

    Task<bool> DeleteLeaveRequest(int id);

    Task<string> ApproveLeave(int leaveRequestId, LeaveActionRequestDto dto);

    Task<string> RejectLeave(int leaveRequestId, LeaveActionRequestDto dto);

    Task<IEnumerable<LeaveRequestResponseDto>> FilterLeaveRequestsByStatus(string status);

    Task<object> GetLeaveStatistics();
}
