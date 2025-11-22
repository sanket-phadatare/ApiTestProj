using _1_Intoduction.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace _1_Intoduction.Controllers
{

    // [RoutePrefix("api/categories")]
    public class CategoryController : ApiController
    {
        #region way2

        //[HttpGet]
        //public HttpResponseMessage GetAll()
        //{
        //    var categories =  new List<Category>
        //    {
        //        new Category { Id = 1, Name = "Beverages", MerchantName = "Contoso" },
        //        new Category { Id = 2, Name = "Condiments", MerchantName = "Fabrikam" },
        //        new Category { Id = 3, Name = "Confections", MerchantName = "Contoso" }
        //    };

        //    return Request.CreateResponse(HttpStatusCode.OK, categories);
        //}

        #endregion way2
        //  [Route("getall")]
        [HttpGet]
        //https://localhost:44307/api/Category
        public IHttpActionResult GetAll()
        {
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Beverages", MerchantName = "Contoso" },
                new Category { Id = 2, Name = "Condiments", MerchantName = "Fabrikam" },
                new Category { Id = 3, Name = "Confections", MerchantName = "Contoso" }
            };

            return Ok(categories);
        }

        // api method to get category by id

        [HttpGet]
        //https://localhost:44307/api/Category/id
        public IHttpActionResult GetbyId( [FromUri]int id)
        {
            Category category = new Category { Id = 1, Name = "Home", MerchantName = "TATA" };

            return Ok(category);
        }


        // api method to create a new category

        [HttpPost]
        //https://localhost:44307/api/Category/
        public IHttpActionResult Create(Category category)
        {
            // code to save category to database goes here
            return Created("DefaultApi", category);
        }



        [HttpPut]
        //api method to update an existing category
        // https://localhost:44307/api/Category
        public IHttpActionResult Update(int id, Category category)
        {
            // code to update category in database goes here
            return StatusCode(HttpStatusCode.NoContent);
        }


        //api methid to delete a category

        [HttpDelete]
        //https://localhost:44307/api/Category/id
        public IHttpActionResult Delete(int? id)
        {
            // code to delete category from database goes here
            return StatusCode(HttpStatusCode.NoContent);
        }
    }
}
