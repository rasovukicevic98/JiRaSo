using FluentValidation;

namespace JiRaso.Application.Tickets.CreateTicket;

public class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.TeamId)
            .NotEmpty()
            .WithMessage("Team is required.");

        RuleFor(x => x.Type)
            .NotNull()
            .WithMessage("Ticket type is required.");

        // State is optional on create: null defaults to "new" in the handler.

        RuleFor(x => x.Title)
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Ticket title is required.");

        RuleFor(x => x.Body)
            .Must(body => !string.IsNullOrWhiteSpace(body))
            .WithMessage("Ticket body is required.");
    }
}
