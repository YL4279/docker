using server.Models;

namespace server.DAL.Interface
{
    public interface IUserDAL
    {

        Task Register(User user);
        Task<User?> GetById(int id);
        //Task <User> Put(User user);
        Task<List<User>> GetUsers();
        Task<User?> GetByEmail(string? email);
    }
}
