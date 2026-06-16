using server.Models;
using server.Models.DTO;

namespace server.BLL.Interface
{
    public interface IGiftService
    {
        Task<List<GiftDTO>> GetAll(string? category = null, int? ticketPrice = null);
        Task<List<GiftDTO>> GetAdmin(string? name = null, string? donorName = null, int? purchaseCount = null, string? sortBy=null);
        Task<GiftDTO?> GetById(int id);
        Task<int> Post(GiftDTO gift);
        Task<GiftDTO?> Put(int id, GiftDTO gift);
        Task Delete(int id);


        //הגרלה
        Task<GiftDTO> PerformRaffle(int giftId);

        //כתיבת דוחות
        Task<byte[]> GenerateReport();
    }
}
