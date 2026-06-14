using EmployeeLeaveManagementApi.DTOs;
using FluentValidation;


namespace EmployeeLeaveManagementApi.Validators;

    public class CreateEmployeeRequestValidator : AbstractValidator<CreateEmployeeRequestDto>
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

        public CreateEmployeeRequestValidator()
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

