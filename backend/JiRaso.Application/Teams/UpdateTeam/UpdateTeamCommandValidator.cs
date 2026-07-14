using FluentValidation;

namespace JiRaso.Application.Teams.UpdateTeam;

public class UpdateTeamCommandValidator : AbstractValidator<UpdateTeamCommand>
{
    public UpdateTeamCommandValidator()
    {
        RuleFor(x => x.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Team name is required.")
            .MaximumLength(200)
            .WithMessage("Team name must not exceed 200 characters.");
    }
}
