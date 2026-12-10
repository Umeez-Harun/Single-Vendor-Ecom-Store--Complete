using ServiceContracts;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    /// <summary>
    /// Works out who is calling a cart / order / shipment endpoint: a signed-in user, or a guest.
    /// A guest is identified by the guestID in the path (kept for existing callers) or, when the
    /// path has none, by the guestID cookie.
    /// </summary>
    internal static class CallerExtensions
    {
        public static Guid? GetUserID(this ClaimsPrincipal user)
        {
            string? id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(id, out Guid userID) ? userID : null;
        }

        /// <summary>
        /// Returns (userID, null) for a signed-in user, otherwise (null, guestID) where guestID
        /// comes from the path or the guestID cookie and may still be null.
        /// </summary>
        public static (Guid? userID, Guid? guestID) ResolveCaller(this ClaimsPrincipal user, Guid? pathGuestID, ICookieService cookieService)
        {
            Guid? userID = user.GetUserID();
            if (userID != null)
            {
                return (userID, null);
            }
            return (null, pathGuestID ?? cookieService.GetGuestID());
        }
    }
}
