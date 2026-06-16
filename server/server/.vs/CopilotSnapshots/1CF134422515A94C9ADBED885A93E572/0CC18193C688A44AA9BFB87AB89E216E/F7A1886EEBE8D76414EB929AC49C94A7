using server.Models;

namespace server.DAL.Interface
{
    public interface ICategoryDAL
    {
        Task<List<Category>> GetAllCategories();
        Task Post(Category category);
        Task Delete(int id);
        Task<bool> IsCategoryExists(string name);
        Task<bool> HasGifts(int categoryId);

    }
}
