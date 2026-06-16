using server.Models;

namespace server.DAL.Interface
{
    public interface IGiftDAL
    {
        Task<List<Gift>> GetAll(string? category = null, int? ticketPrice = null);
        Task<List<Gift>> GetAdmin(string? name = null, string? donorName = null, int? purchaseCount = null, string? sortBy = null);
        Task<Gift?> GetById(int id);
        Task <int> Post(Gift gift);
        Task <Gift?>Put(Gift gift);
        Task Delete(int id);     
        Task<bool> HasPurches(int id);
        Task UpdateWinner(int giftId, int userId);
    }

}
