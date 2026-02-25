using server.Models;
using server.Models.DTO;

namespace server.BLL.Interface
{
    public interface ITokenService
    {
        string GenerateToken(AuthUserDTO user);
    }
}
