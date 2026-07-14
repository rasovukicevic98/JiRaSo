using FluentValidation;

namespace JiRaso.Application.Epics.CreateEpic;

public class CreateEpicCommandValidator : AbstractValidator<CreateEpicCommand>
{
    public CreateEpicCommandValidator()
    {
        RuleFor(x => x.TeamId)
            .NotEmpty()
            .WithMessage("Team is required.");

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
