using server.Models.DTO;

namespace server.BLL.Interface
{
    public interface ICartService
    {
        // ניהול סל קניות
        Task AddToCart(AddToCartDTO addToCartDto, int userId);
        Task<List<CartItemDTO>> GetCart(int userId);
        Task UpdateQuantity(int itemId, int userId, int quantity);
        Task RemoveFromCart(int itemId, int userId);

        // רכישה
        Task Checkout(int userId);
    }
}
