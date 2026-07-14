namespace JiRaso.Application.Common;

public static class AuthErrors
{
    public static readonly Error DuplicateEmail = Error.Conflict(
        "Auth.DuplicateEmail",
        "An account with this email already exists.");

    public static readonly Error InvalidCredentials = Error.Unauthorized(
        "Auth.InvalidCredentials",
        "Invalid email or password.");

    public static readonly Error EmailNotVerified = Error.Unauthorized(
        "Auth.EmailNotVerified",
        "Email not verified. Please check your inbox or request a new verification email.");

    public static readonly Error TokenNotFound = Error.NotFound(
        "Auth.TokenNotFound",
        "Verification token not found.");

    public static readonly Error TokenAlreadyUsed = Error.Conflict(
        "Auth.TokenAlreadyUsed",
        "Token already used.");

    public static readonly Error TokenExpired = Error.Conflict(
        "Auth.TokenExpired",
        "Token expired. Request a new verification email.");

    public static readonly Error ResetTokenNotFound = Error.NotFound(
        "Auth.ResetTokenNotFound",
        "Password reset token not found.");

    public static readonly Error ResetTokenAlreadyUsed = Error.Conflict(
        "Auth.ResetTokenAlreadyUsed",
        "Password reset token already used.");

    public static readonly Error ResetTokenExpired = Error.Conflict(
        "Auth.ResetTokenExpired",
        "Password reset token expired. Request a new password reset email.");
}

public static class CommentErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Comment.NotFound",
        "Comment not found.");

    public static readonly Error NotAuthor = Error.Forbidden(
        "Comment.NotAuthor",
        "Only the author can modify this comment.");
}

public static class TeamErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Team.NotFound",
        "Team not found.");

    public static readonly Error DuplicateName = Error.Conflict(
        "Team.DuplicateName",
        "A team with this name already exists.");

    public static readonly Error HasDependencies = Error.Conflict(
        "Team.HasDependencies",
        "Cannot delete a team that has tickets or epics.");
}

public static class EpicErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Epic.NotFound",
        "Epic not found.");

    public static readonly Error HasTickets = Error.Conflict(
        "Epic.HasTickets",
        "Cannot delete an epic that is referenced by tickets.");
}

public static class TicketErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Ticket.NotFound",
        "Ticket not found.");

    public static readonly Error EpicTeamMismatch = Error.Validation(
        "Ticket.EpicTeamMismatch",
        "The selected epic does not belong to the ticket's team.");
}
