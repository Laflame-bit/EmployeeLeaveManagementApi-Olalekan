using FluentValidation;
using EmployeeLeaveManagementApi.DTOs;
namespace EmployeeLeaveManagementApi.Validators;

public class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequestDto>
{
    private readonly string[] Departments =
    {
        "Research",
        "Engineering",
        "Product",
        "Design",
        "Quality Assurance",
        "Information Technology",
        "Data Analytics",
        "Business Development",
        "Marketing",
        "Customer Support",
        "Human Resources",
        "Finance",
        "Compliance",
        "Operations"
    };

    public UpdateEmployeeRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Department)
            .NotEmpty()
            .Must(x => Departments.Contains(x))
            .WithMessage("Invalid department.");
    }
}