using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface ICookieService
    {
        void SetGuestID(Guid guestID);
        Guid? GetGuestID();
        void DeleteGuestID();
        void SetAuthCookies(string accessToken, string refreshToken);
        string? readRefreshToken();
        void DeleteAuthCookie();
    }
}
