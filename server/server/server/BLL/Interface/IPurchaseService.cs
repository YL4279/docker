using server.Models.DTO;

namespace server.BLL.Interface
{
    public interface IPurchaseService
    {
        // הצגת כל הרכישות עם אפשרות מיון וסינון
        // מיון: date, expensive (לפי מחיר מתנה), mostpurchased (לפי כמות), buyer, gift
        // סינון: לפי שם מתנה או שם תורם
        Task<List<PurchaseDTO>> GetAllPurchases(
            string? sortBy = null
        );
        
        // הצגת רוכשים למתנה מסוימת
        Task<GiftPurchasersDTO> GetPurchasersByGift(int giftId);
        
        // הצגת רכישות של משתמש מסוים (בהנחה שהמשתמש מחובר)
        Task<List<PurchaseDTO>> GetUserPurchases(int userId);
    }
}
