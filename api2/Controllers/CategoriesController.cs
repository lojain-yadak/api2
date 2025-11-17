using api2.Data;
using api2.DTOs;
using api2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace api2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpPost("")]
        public IActionResult Create(CreateCategory request)
        {
            var category = new Category()
            {
                Name = request.Name,
            };
            context.Categories.Add(category);
            context.SaveChanges();
            return Ok(new { message = "success" });
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id) {
            var category = context.Categories.Find(id);
            var categoryDto = new CreateCategory()
            {
                Name = category.Name
            };
            return Ok(new { categoryDto });

        }
        [HttpGet("")]
        public IActionResult GetAll() { 
        var categories =context.Categories.ToList();
            var catDto = new List<CreateCategory>();
            foreach (var category in categories)
            {
                catDto.Add(new CreateCategory()
                {
                    Name = category.Name,
                });
            }
            return Ok(new { categories=catDto });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            var category = context.Categories.Find(id);
            context.Categories.Remove(category);
            context.SaveChanges();
            return Ok(new { message = "success" });
        }


        [HttpPatch("{id}")]
        public IActionResult Update(CreateCategory request, int id)
        {
            var category = context.Categories.Find(id);
            category.Name = request.Name;
            
            context.SaveChanges();
            return Ok(new { message = "success" });


        }
    }
}
