using _1_Intoduction.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Web.Http;
using System.Data.Entity;


namespace _1_Intoduction.Controllers
{
    public class CategoriesController : ApiController
    {

        ProductDBContext _dbcontext = new ProductDBContext();

        [HttpGet]
        public IHttpActionResult GetCategories()
        {
            var categories = _dbcontext.Categories.ToList();
            return Ok(categories);
        }


        [HttpGet]

        public IHttpActionResult GetCategoryByID(int? id)
        {
            var category = _dbcontext.Categories.Find(id);
            return Ok(category);
        }


        [HttpPost]
        public IHttpActionResult Create(Category category)
        {
            try
            {
                if (category != null)
                {
                    _dbcontext.Categories.Add(category);
                    _dbcontext.SaveChanges();
                    return Created("DefaultsApi", category);
                }
                else
                {
                    return BadRequest("Category is null");   //400 //Client Error
                }
            }
            catch (Exception ex)
            {
                return InternalServerError();  //500 //Server Error
            }
        }


        [HttpPut]

        public IHttpActionResult Update(int? id, Category category)
        {

            try
            {
                if (id > 0)
                {
                    if (category != null && id == category.Id)
                    {
                        _dbcontext.Categories.Attach(category);
                        _dbcontext.Entry(category).State = EntityState.Modified;
                        _dbcontext.SaveChanges();
                        return Ok(true);   //200 //Success  
                    }
                    else
                    {
                        return BadRequest("Category is null or ID mismatch");   //400 //Client Error
                    }
                }
                else
                {
                    return BadRequest("Invalid Category ID");   //400 //Client Error
                }
            }
            catch (Exception ex)
            {
                return InternalServerError();  //500 //Server Error
            }

        }


        [HttpDelete]

        public IHttpActionResult Delete(int? id)
        {
            try
            {
                if (id > 0)
                {
                    var category = _dbcontext.Categories.Find(id);
                    if (id != 0)
                    {
                        _dbcontext.Categories.Remove(category);
                        _dbcontext.SaveChanges();
                    }
                    else
                    {
                        return NotFound();   //404 //Not Found


                    }

                    return Ok();   //200 //Success
                }
                else
                {
                    return NotFound();   //404 //Not Found
                }

            }

            catch (Exception ex)
            {
                return InternalServerError();  //500 //Server Error
            }
        }

    }
}
