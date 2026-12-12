namespace __P__.Application.Contracts.Identity;

/// <summary>The user of the current request (used for auditing).</summary>
public interface IUserService
{
    /// <summary>Id of the authenticated user, or null for anonymous requests.</summary>
    string? GetUserId();
}
