using CertExpiry.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CertExpiry.Api.Auth;

/// <summary>
/// Fake sign-in for the sandbox: the caller sends the user ID in the X-User-Id header.
/// The PRD says roles already exist, so the dry run does not build real authentication.
/// Deactivated users are treated as not signed in.
/// </summary>
public sealed class CurrentUserAccessor(IHttpContextAccessor http, AppDbContext db)
{
    public const string HeaderName = "X-User-Id";

    public async Task<User?> GetAsync(CancellationToken cancellationToken = default)
    {
        var raw = http.HttpContext?.Request.Headers[HeaderName].ToString();
        if (!int.TryParse(raw, out var userId))
        {
            return null;
        }

        return await db.Users
            .Include(u => u.Organization)
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken);
    }
}
