using FluentValidation;
using EmployeeLeaveManagementApi.DTOs;
namespace EmployeeLeaveManagementApi.Validators;

public class LeaveActionRequestValidator : AbstractValidator<LeaveActionRequestDto>
{
    public LeaveActionRequestValidator()
    {
        RuleFor(x => x.ApproverId)
            .GreaterThan(0);
    }
}