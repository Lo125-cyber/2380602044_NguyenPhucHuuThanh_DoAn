using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

public class EmailSender : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var mail = "...";
        var pm = "...";
        var client = new SmtpClient("...", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(mail, pm)
        };
        await client.SendMailAsync(new MailMessage(mail, email, subject, htmlMessage) { IsBodyHtml = true });
    }
}
