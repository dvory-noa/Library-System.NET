using Microsoft.AspNetCore.Http;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public bool IsAdmin()
    {
        // לוגיקה לבדוק אם המשתמש הוא מנהל
        var userRole = httpContextAccessor.HttpContext.User.FindFirst("role")?.Value;
        return userRole == "Admin";
    }

    public int GetUserId()
    {
        var userClaim = httpContextAccessor.HttpContext.User.FindFirst("id");

        if (userClaim == null)
        {
            throw new InvalidOperationException("User ID claim not found.");
        }

        return int.Parse(userClaim.Value);
    }

}