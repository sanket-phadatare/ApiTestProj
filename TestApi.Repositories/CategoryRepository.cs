using System.Collections.Generic;
using System.Linq;
using TestApi.DAL;

public class CategoryRepository : ICategoryRepository
{
    ProductDbContext _context = new ProductDbContext();

    public List<Category> GetAll()
    {
       return _context.Categories.ToList();
    }
}