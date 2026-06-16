using server.Models;
using server.Models.DTO;

namespace server.BLL.Interface
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllCategories();
        Task Post(CategoryDTO category);
        Task Delete(int id);
    }
}
