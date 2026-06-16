using System.Threading.Tasks;

namespace server.BLL.Interface
{
    public interface IEmailService
    {
        Task<bool> SendEmail(string toEmail, string subject, string body);
    }
}
