using FluentValidation;

namespace JiRaso.Application.Tickets.UpdateTicket;

public class UpdateTicketCommandValidator : AbstractValidator<UpdateTicketCommand>
{
    public UpdateTicketCommandValidator()
    {
        RuleFor(x => x.TeamId)
            .NotEmpty()
            .WithMessage("Team is required.");

        RuleFor(x => x.Type)
            .NotNull()
            .WithMessage("Ticket type is required.");

        RuleFor(x => x.State)
            .NotNull()
            .WithMessage("Ticket state is required.");

        RuleFor(x => x.Title)
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Ticket title is required.");

        RuleFor(x => x.Body)
            .Must(body => !string.IsNullOrWhiteSpace(body))
            .WithMessage("Ticket body is required.");
    }
}
