using FluentValidation;

namespace JiRaso.Application.Comments.UpdateComment;

public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    public UpdateCommentCommandValidator()
    {
        RuleFor(x => x.TicketId)
            .NotEmpty()
            .WithMessage("Ticket is required.");

        RuleFor(x => x.CommentId)
            .NotEmpty()
            .WithMessage("Comment is required.");

        RuleFor(x => x.Body)
            .Must(body => !string.IsNullOrWhiteSpace(body))
            .WithMessage("Comment body is required.");
    }
}
