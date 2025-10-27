using FluentValidation;

namespace AdessoWorldLeague.Application.Operations.Draw.Commands.CreateDraw;

public class CreateDrawValidator : AbstractValidator<CreateDrawRequest>
{
    public CreateDrawValidator()
    {
        RuleFor(x => x.DrawerFirstName)
            .NotEmpty().WithMessage("İsim boş olamaz.")
            .MinimumLength(2).WithMessage("İsim en az 2 karakter olmalıdır.")
            .MaximumLength(50).WithMessage("İsim en fazla 50 karakter olabilir.");

        RuleFor(x => x.DrawerLastName)
            .NotEmpty().WithMessage("Soyisim boş olamaz.")
            .MinimumLength(2).WithMessage("Soyisim en az 2 karakter olmalıdır.")
            .MaximumLength(50).WithMessage("Soyisim en fazla 50 karakter olabilir.");

        RuleFor(x => x.GroupCount)
            .Must(x => x == 4 || x == 8)
            .WithMessage("Grup sayısı sadece 4 veya 8 olabilir.");
    }
}

