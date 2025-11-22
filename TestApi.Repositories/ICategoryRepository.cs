using System.Collections.Generic;
using TestApi.DAL;

public interface ICategoryRepository
{
    List<Category> GetAll();
}