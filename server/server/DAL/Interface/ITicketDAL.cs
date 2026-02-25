using server.Models;
using server.Models.DTO;

namespace server.DAL.Interface
{
    public interface ITicketDAL
    {
        // --- צד לקוח (סל קניות) ---
        Task Add(Ticket ticket); // יצירת שורה חדשה
        Task Update(Ticket ticket); // עדכון כמות (במקרה וכבר קיים בסל)
        Task Delete(int id); // מחיקה מהסל (רק אם לא נרכש)
        Task<Ticket?> GetTicketInCart(int userId, int giftId); // בדיקת כפילות בסל
        Task<List<Ticket>> GetCartByUserId(int userId); // שליפת כל הפריטים בסטטוס טיוטה
        Task<Ticket?> GetById(int id);


        // --- צד הנהלה (הגרלות ודוחות) ---
        Task<List<Ticket>> GetLottoTickets(int giftId);

        // --- תהליך רכישה ---
        Task PayForCart(int userId); // העברת כל הסל לסטטוס "נרכש"

        // --- ניהול רכישות (מסך הנהלה) ---
        Task<List<Ticket>> GetAllPurchases(
            string? sortBy = null
        ); 
        Task<List<Ticket>> GetPurchasesByGiftId(int giftId); // רכישות למתנה מסוימת
        Task<List<Ticket>> GetPurchasesByUserId(int userId); // רכישות של משתמש מסוים
        
        // קיבוץ רוכשים לפי מתנה - עם חישובים ב-SQL
        Task<List<PurchaserDetailDTO>> GetPurchasersGroupedByGift(int giftId);
    }
}
