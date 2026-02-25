using server.BLL.Interface;
using System.Net;
using System.Net.Mail;
namespace server.BLL
{
    public class EmailService : IEmailService
    {

        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }
        public async Task<bool> SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var mailSettings = _configuration.GetSection("EmailSettings");

                string senderEmail = mailSettings["SenderEmail"];
                string senderPassword = mailSettings["SenderPassword"];
                string smtpHost = mailSettings["Host"];
                int smtpPort = int.Parse(mailSettings["Port"]);

                // בדיקה שההגדרות קיימות
                if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(senderPassword))
                {
                    throw new Exception("Email settings are missing in appsettings.json");
                }

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(senderEmail, senderPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(senderEmail, "Chinese Sale "),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true,
                    };

                    mailMessage.To.Add(toEmail);

                    await client.SendMailAsync(mailMessage);
                    _logger.LogInformation($"Email sent successfully to {toEmail}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {toEmail}");
                throw;
            }
        }
    }

}
