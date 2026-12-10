using Microsoft.AspNetCore.Http;
using ServiceContracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CookieService : ICookieService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CookieService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetGuestID(Guid guestID)
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Append("guestID", guestID.ToString(), new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(60),
            });
        }

        public Guid? GetGuestID()
        {
            string? guestID = _httpContextAccessor.HttpContext?.Request.Cookies["guestID"];
            return Guid.TryParse(guestID, out Guid id) ? id : null;
        }

        public void DeleteGuestID()
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("GuestID");
        }

        public void SetAuthCookies(string accessToken, string refreshToken)
        {
            HttpContext? context = _httpContextAccessor.HttpContext;
            if(context == null)
            {
                return;
            }
            context.Response.Cookies.Append("accessToken", accessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddMinutes(60),
            });
            context.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });
        }

        public string? readRefreshToken()
        {
            return _httpContextAccessor.HttpContext?.Request.Cookies["RefreshToken"];
        }

        public void DeleteAuthCookie()
        {
            HttpContext? context = _httpContextAccessor.HttpContext;

            context?.Response.Cookies.Delete("AccessToken");
            context?.Response.Cookies.Delete("RefreshToken");
        }
    }
}
