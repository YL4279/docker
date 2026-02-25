
using server.Models.DTO;

namespace server.BLL.Interface
{
    public interface IUserService
    {
        Task Register(UserDTO user);
        Task<UserDTO> GetById(int id);
        Task<List<UserDTO>> GetUsers();
        Task <AuthUserDTO?> Login(string? email, string? password);
    }
}
