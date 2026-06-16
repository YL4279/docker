using server.Models;

namespace server.DAL.Interface
{
    public interface IDonorDAL
    {
        Task Post(Donor donor);
        Task Delete(int id);
        Task<Donor> Put(Donor donor);
        Task<List<Donor>> GetDonors(string? name=null, string? email = null, string? giftName = null);  
        Task<Donor?> GetDonorById(int id);
        Task<Donor?> GetByEmail(string email);
        Task<Donor?> GetByIdentity(string identityNumber);
    }
}
