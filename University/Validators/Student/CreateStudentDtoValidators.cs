using FluentValidation;
using University.Entities.DTOs.StudentDto;

namespace University.Validators.Student
{
    public class CreateStudentDtoValidators:AbstractValidator<CreateStudentDto>
    {
        public CreateStudentDtoValidators()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");
            RuleFor(s => s.Age)
                .InclusiveBetween(16, 100).WithMessage("Age must be between 16 and 100.");
            RuleFor(s => s.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email is required.")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");
        }
    }
}
