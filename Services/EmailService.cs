using System.Net.Mail;
using System.Net;

namespace PhysioVisionAPI.Services
{
    
        public class EmailService
        {
            private readonly IConfiguration _config;
            public EmailService(IConfiguration config)
            {
                _config = config;
            }

            public void SendEmail(string to, string subject, string body)
            {
                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(_config["Email:From"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mail.To.Add(to);

                SmtpClient smtp = new SmtpClient
                {
                    Host = _config["Email:Host"],
                    Port = int.Parse(_config["Email:Port"]),
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(
                    _config["Email:Username"],
                    _config["Email:Password"]
                )
                };

                smtp.Send(mail);
            }
        }
    }

