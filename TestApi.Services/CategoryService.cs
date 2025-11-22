using System.Collections.Generic;
using System.Linq;

public class CategoryService : ICategoryService
{
    CategoryRepository _repo = new CategoryRepository();
    public List<CategoryModel> GetAllCategories()
    {
       return _repo.GetAll().Select(c => new CategoryModel
       {
           Id = c.Id,
           Name = c.Name,
           MerchantName = c.MerchantName
       }).ToList();
    }
}