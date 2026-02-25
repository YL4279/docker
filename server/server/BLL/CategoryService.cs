using AutoMapper;
using server.BLL.Interface;
using server.DAL;
using server.DAL.Interface;
using server.Models;
using server.Models.DTO;
using server.Exceptions;

namespace server.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryDAL _categoryDAL;
        private readonly IMapper _mapper;
        public CategoryService(ICategoryDAL categoryDAL,IMapper mapper)
        {
            this._categoryDAL = categoryDAL;
            this._mapper = mapper;
        }
        public async Task<List<CategoryDTO>> GetAllCategories()
        {
            var categories = await _categoryDAL.GetAllCategories();
            return _mapper.Map<List<CategoryDTO>>(categories);
        }
        public async Task Post(CategoryDTO categoryDto)
        {
            if (categoryDto == null || string.IsNullOrWhiteSpace(categoryDto.Name))
            {
                throw new BusinessException("שם קטגוריה לא יכול להיות ריק");
            }
            if (await _categoryDAL.IsCategoryExists(categoryDto.Name))
            {
                throw new ConflictException("קטגוריה עם שם זה כבר קיימת");
            }
            var categoryEntity = _mapper.Map<Category>(categoryDto);
            await _categoryDAL.Post(categoryEntity);
        }
        public async Task Delete(int id)
        {
            if (id <= 0)
            {
                throw new BusinessException("קטגוריה לא חוקית למחיקה");
            }

            bool hasGifts = await _categoryDAL.HasGifts(id);
            if (hasGifts)
            {
                throw new ConflictException("לא ניתן למחוק קטגוריה שיש לה מתנות משוייכות");
            }

            await _categoryDAL.Delete(id);
        }
    }
}