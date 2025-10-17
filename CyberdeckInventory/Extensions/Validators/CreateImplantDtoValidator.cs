using CyberdeckInventory.Dto;
using FluentValidation;

namespace CyberdeckInventory.Extensions.Validators
{
    public class CreateImplantDtoValidator : AbstractValidator<CreateImplantDto>
    {
        public CreateImplantDtoValidator()
        {
            RuleFor(i => i.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100).WithMessage("Name length must be less than 100");
            
            RuleFor(i => i.Manufacturer)
                .NotEmpty().WithMessage("Manufacturer is required");
            
            RuleFor(i => i.Slot)
                .NotEmpty().WithMessage("Slot is required");
            
            RuleFor(i => i.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be non-negative");
            
            RuleFor(i => i.Description)
                .NotEmpty().WithMessage("Description cannot be empty");
        }
    }
}
