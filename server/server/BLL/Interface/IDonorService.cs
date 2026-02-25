using server.Models;
using server.Models.DTO;

namespace server.BLL.Interface
{
    public interface IDonorService
    {
        Task Post(DonorDTO donor);
        Task Delete(int id);
        Task<DonorDTO> Put(int id,DonorDTO donor);
        Task<List<DonorDTO>> GetDonors(string? name = null, string? email = null, string? giftName = null);
        Task<DonorDTO?> GetDonorById(int id);
    }
}

