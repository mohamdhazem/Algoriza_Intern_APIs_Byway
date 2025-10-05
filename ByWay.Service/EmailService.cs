using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Services.Contracts;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace ByWay.Service
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration configuration)
        {
            _config = configuration;
        }
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpServer = _config["Email:SMTPServer"];
            var smtpPort = int.Parse(_config["Email:SMTPPort"]);
            var username = _config["Email:Username"];
            var password = _config["Email:Password"];
            var useTls = bool.Parse(_config["Email:UseTLS"]);
            var emailFrom = _config["Email:EmailFrom"];
            var displayName = _config["Email:EmailDisplayName"];

            var mimeMessage = new MimeMessage()
            {
                Subject = subject,
                Body = new TextPart("html") { Text = body }
            };
            mimeMessage.From.Add(new MailboxAddress(displayName, emailFrom));
            mimeMessage.To.Add(MailboxAddress.Parse(toEmail));


            using var smtpClient = new MailKit.Net.Smtp.SmtpClient();
            await smtpClient.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(username, password);
            await smtpClient.SendAsync(mimeMessage);
            await smtpClient.DisconnectAsync(true);
        }
    }
}
