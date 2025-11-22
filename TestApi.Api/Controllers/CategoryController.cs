using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace TestApi.Api.Controllers
{
    public class CategoryController : ApiController
    {
        CategoryService _service = new CategoryService();

        [HttpGet]
         public IHttpActionResult GetAll()
        {
            var categories = _service.GetAllCategories();
            return Ok(categories);
        }
    }
}
