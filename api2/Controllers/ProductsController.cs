using api2.Data;
using api2.DTOs;
using api2.Models;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        ApplicationDbContext context=new ApplicationDbContext();
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var products = context.products.ToList();
            return Ok(new {products});
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id) {
            var product = context.products.Find(id);
            return Ok(new { product });
        }

        [HttpPost("")]
        public IActionResult Create(CreateProduct request) {

            var product = new Product()
            {
                Name = request.Name,
            };
            context.products.Add(product);
            return Ok(new { message="success" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            var product = context.products.Find(id);
            context.products.Remove(product);
            context.SaveChanges();
            return Ok(new { message="success" });
        }

        [HttpPatch("{id}")]
        public IActionResult Update(Product request, int id) { 
        var product = context.products.Find(id);
            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            context.SaveChanges();
            return Ok(new { message = "success" });


        }

    }
}
