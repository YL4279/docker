using Microsoft.EntityFrameworkCore;
using server.DAL.Interface;
using server.Models;

namespace server.DAL
{
    public class UserDAL : IUserDAL
    {
        private readonly ChineseSaleContext _chSaContext;

        public UserDAL(ChineseSaleContext _chSaContext)
        {
            this._chSaContext = _chSaContext;
            
        }
        public async Task<List<User>> GetUsers()
        {
            return await _chSaContext.Users
                .Include(t => t.Tickets).
                AsNoTracking().
                ToListAsync();
        }
        public async Task<User?> GetById(int id)
        {
            return await _chSaContext.Users
                .Include(u => u.Tickets)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task Register(User user)
        {
            _chSaContext.Users.Add(user);
            await _chSaContext.SaveChangesAsync();
        }

        //public async Task<User> Put(User user)
        //{
        //    _chSaContext.Users.Update(user);
        //    await _chSaContext.SaveChangesAsync();
        //    return user;
        //}
        //public async Task Delete(int id)
        //{
        //    var user = await _chSaContext.Users.FindAsync(id);
        //    if (user != null)
        //    {
        //        _chSaContext.Users.Remove(user);
        //        await _chSaContext.SaveChangesAsync();
        //    }
            
        //}
        public async Task<User?> GetByEmail(string? email)
        {
            return await _chSaContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
