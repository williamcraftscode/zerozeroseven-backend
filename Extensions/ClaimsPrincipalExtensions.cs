using System.Security.Claims;

namespace Backend.Extensions
{
    /// <summary>
    /// Extension methods for extracting user context from claims
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>
        /// Gets the user ID from JWT claims
        /// </summary>
        /// <param name="user">ClaimsPrincipal from HttpContext.User</param>
        /// <returns>User ID string</returns>
        /// <exception cref="UnauthorizedAccessException">When user ID claim is not found</exception>
        public static string GetUserId(this ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst("sub")?.Value ?? user.FindFirst("user_id")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedAccessException("User ID claim not found");
            }

            return userId;
        }

        /// <summary>
        /// Gets the user email from JWT claims
        /// </summary>
        public static string GetUserEmail(this ClaimsPrincipal user)
        {
            var email = user.FindFirst(ClaimTypes.Email)?.Value ?? user.FindFirst("email")?.Value;

            if (string.IsNullOrEmpty(email))
            {
                throw new UnauthorizedAccessException("User email claim not found");
            }

            return email;
        }

        /// <summary>
        /// Gets user roles from JWT claims
        /// </summary>
        public static IEnumerable<string> GetUserRoles(this ClaimsPrincipal user)
        {
            return user.FindAll(ClaimTypes.Role).Select(c => c.Value);
        }

        /// <summary>
        /// Checks if the user has a specific role
        /// </summary>
        public static bool HasRole(this ClaimsPrincipal user, string role)
        {
            return user.IsInRole(role);
        }
    }
}