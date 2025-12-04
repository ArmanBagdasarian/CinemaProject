using CinemaProject.BLL.Services.Interfaces;
using System.Net;
using System.Net.Mail;

namespace CinemaProject.BLL.Services
{
    public class EmailSenderAsync : IEmailSender
    {
        public string FromEmail = "baghdasaryan1@mail.ru";
        public string FromSMTPPassword = "UUDF6lf6bNf5sGQuEeDD";
        public async Task EmailSendAsync(string ToEmail, string Subject, string Message)
        {
            using var smtp = new SmtpClient("smtp.mail.ru", 587)
            {
                Credentials = new NetworkCredential(FromEmail, FromSMTPPassword),
                EnableSsl = true
            };
            using var message = new MailMessage(FromEmail, ToEmail, Subject, Message)
            {
                IsBodyHtml = true
            };
            try
            {
                 await smtp.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                var exeption = ex.Message;
                throw;
            }


        }

    }

}
