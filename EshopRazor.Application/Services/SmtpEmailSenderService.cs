using EshopRazor.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Application.Services
{
    public class SmtpEmailSenderService : IEmailSender
    {
        private readonly IConfiguration _cfg;
        public SmtpEmailSenderService(IConfiguration cfg) { _cfg = cfg; }

        public async Task SendEmailAsync(string to, string subject, string htmlBody)
        {
            var smtp = _cfg["Smtp:Host"];
            if (string.IsNullOrEmpty(smtp)) return; // disabled

            var port = int.Parse(_cfg["Smtp:Port"] ?? "25");
            var user = _cfg["Smtp:User"];
            var pass = _cfg["Smtp:Pass"];
            var from = _cfg["Smtp:From"] ?? user;

            using var client = new SmtpClient(smtp, port)
            {
                EnableSsl = bool.Parse(_cfg["Smtp:EnableSsl"] ?? "true"),
                Credentials = new NetworkCredential(user, pass)
            };

            var mail = new MailMessage(from, to, subject, htmlBody) { IsBodyHtml = true };
            await client.SendMailAsync(mail);
        }
    }
}
