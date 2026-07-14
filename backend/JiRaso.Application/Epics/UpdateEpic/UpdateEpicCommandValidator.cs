using FluentValidation;

namespace JiRaso.Application.Epics.UpdateEpic;

public class UpdateEpicCommandValidator : AbstractValidator<UpdateEpicCommand>
{
    public UpdateEpicCommandValidator()
    {
        RuleFor(x => x.Title)
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Epic title is required.")
            .MaximumLength(200)
            .WithMessage("Epic title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Epic description must not exceed 2000 characters.")
            .When(x => x.Description is not null);
    }
}
