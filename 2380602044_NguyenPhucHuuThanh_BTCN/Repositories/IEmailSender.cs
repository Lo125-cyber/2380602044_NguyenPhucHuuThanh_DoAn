using System.Net;
using System.Net.Mail;
namespace _2380602044_NguyenPhucHuuThanh_BTCN.Repositories
{
    public interface IEmailSender { Task SendEmailAsync(string email, string subject, string message); }
    public class EmailSender : IEmailSender 
    {
        public async Task SendEmailAsync(string email, string subject, string message)
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("...", "...")
            };
            await client.SendMailAsync(new MailMessage("...", email, subject, message) { IsBodyHtml = true});
        }
    }
}
