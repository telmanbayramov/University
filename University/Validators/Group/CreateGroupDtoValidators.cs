using FluentValidation;
using University.Entities.DTOs.GroupDto;

namespace University.Validators.Group
{
    public class CreateGroupDtoValidators: AbstractValidator<CreateGroupDto>
    {
        public CreateGroupDtoValidators()
        {
            RuleFor(g => g.Name)
                .NotEmpty().WithMessage("Group name is required.")
                .MaximumLength(100).WithMessage("Group name must not exceed 100 characters.");
            RuleFor(g => g.Description)
                .MaximumLength(200).WithMessage("Description must not exceed 200 characters.");

        }
    }
}
