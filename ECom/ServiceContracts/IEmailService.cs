using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IEmailService
    {
        Task<string> SendEmailConfirmLink(ApplicationUser user, string email, string link);
        Task<string> SendPasswordRestLink(ApplicationUser user, string email, string link);
    }
}
