using FluentValidation;

namespace JiRaso.Application.Tickets.UpdateTicketState;

public class UpdateTicketStateCommandValidator : AbstractValidator<UpdateTicketStateCommand>
{
    public UpdateTicketStateCommandValidator()
    {
        RuleFor(x => x.State)
            .NotNull()
            .WithMessage("Ticket state is required.");
    }
}
