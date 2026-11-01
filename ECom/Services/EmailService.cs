using brevo_csharp.Api;
using Entities;
using Microsoft.Extensions.Configuration;
using ServiceContracts;
using System;
using System.Collections.Generic;
using System.Text;
using BrevoModel = brevo_csharp.Model;
namespace Services
{
    public class EmailService : IEmailService
    {
        private readonly TransactionalEmailsApi _emailApi;
        private readonly IConfiguration _configuration;
        public EmailService(TransactionalEmailsApi emailApi, IConfiguration configuration)
        {
            _emailApi = emailApi;
            _configuration = configuration;
        }

        public async Task<string> SendEmailConfirmLink(ApplicationUser user, string email, string link)
        {
            BrevoModel.SendSmtpEmail emailMessage = new BrevoModel.SendSmtpEmail();
            BrevoModel.SendSmtpEmailSender sender = new BrevoModel.SendSmtpEmailSender("Anzar's Store",_configuration["Brevo:Sender"]);
            BrevoModel.SendSmtpEmailTo recepient = new BrevoModel.SendSmtpEmailTo(email, user.UserName);

            emailMessage.Sender = sender;
            emailMessage.To = new List<BrevoModel.SendSmtpEmailTo>()
            {
                recepient
            };

            emailMessage.Subject = "Confirm your Email Address";
            emailMessage.TextContent = $"Please click the link to Confirm Your Email Address {link}";

            BrevoModel.CreateSmtpEmail result = await _emailApi.SendTransacEmailAsync(emailMessage);
            return result.MessageId;
        }

        public async Task<string> SendPasswordRestLink(ApplicationUser user, string email, string link)
        {
            BrevoModel.SendSmtpEmail emailMessage = new BrevoModel.SendSmtpEmail();
            BrevoModel.SendSmtpEmailSender sender = new BrevoModel.SendSmtpEmailSender("Anzar's", _configuration["Brevo:Sender"]);
            BrevoModel.SendSmtpEmailTo recepient = new BrevoModel.SendSmtpEmailTo(user.UserName, email);

            emailMessage.Sender = sender;
            emailMessage.To = new List<BrevoModel.SendSmtpEmailTo>()
            {
                recepient
            };
            emailMessage.Subject = "Reset Your Password";
            emailMessage.TextContent = $"Click The Link to reset Your Password. {link}";

            BrevoModel.CreateSmtpEmail result = await _emailApi.SendTransacEmailAsync(emailMessage);
            return result.MessageId;
        }
    }
}
