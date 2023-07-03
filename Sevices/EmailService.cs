using Microsoft.AspNetCore.Mvc;
using MimeKit;
using NuGet.Protocol;
using MailKit.Net.Smtp;

namespace Instagram.Services
{
    public class EmailService
    {
        public async Task SendEmail(string email, string subject, string message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("Администрация сайта", "instagram100gramm@mail.ru"));
            emailMessage.To.Add(new MailboxAddress("", email));
            emailMessage.Subject = subject;
            emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = message };

            using (SmtpClient client = new SmtpClient())
            {
                await client.ConnectAsync("smtp.mail.ru", 25, false);
                await client.AuthenticateAsync("instagram100gramm@mail.ru", "nevkHpCJSZHmvgAPgAcp");
                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }
        //Пароль от почты: IloriOzP3M-1   Имя: instagram100gramm
    }
}
