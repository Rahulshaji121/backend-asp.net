using Microsoft.AspNetCore.Mvc;
using ProductAPI.Models;

namespace ProductAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Mobile", Price = 950, Image = "img.jpg" },
                new Product { Id = 2, Name = "Laptop", Price = 650, Image = "img.jpg" },
                new Product { Id = 3, Name = "Headphones", Price = 250, Image = "img.jpg" },
                new Product { Id = 4, Name = "Tablet", Price = 100, Image = "img.jpg" },
                new Product { Id = 5, Name = "Smart Watch", Price = 550, Image = "img.jpg" },
                new Product { Id = 6, Name = "Camera", Price = 850, Image = "img.jpg" },
                new Product { Id = 7, Name = "TV", Price = 300, Image = "img.jpg" },
                new Product { Id = 8, Name = "Keyboard", Price = 150, Image = "img.jpg" },
                new Product { Id = 9, Name = "Mouse", Price = 200, Image = "img.jpg" },
                new Product { Id = 10, Name = "Monitor", Price = 400, Image = "img.jpg" },
                new Product { Id = 11, Name = "Speaker", Price = 750, Image = "img.jpg" },
                new Product { Id = 12, Name = "Router", Price = 400, Image = "img.jpg" },
                new Product { Id = 13, Name = "Charger", Price = 850, Image = "img.jpg" },
                new Product { Id = 14, Name = "Power Bank", Price = 600, Image = "img.jpg" },
                new Product { Id = 15, Name = "Air Conditioner", Price = 350, Image = "img.jpg" },
                new Product { Id = 16, Name = "Fan", Price = 300, Image = "img.jpg" },
                new Product { Id = 17, Name = "Washing Machine", Price = 1000, Image = "img.jpg" },
                new Product { Id = 18, Name = "Refrigerator", Price = 500, Image = "img.jpg" },
                new Product { Id = 19, Name = "Microwave", Price = 250, Image = "img.jpg" },
                new Product { Id = 20, Name = "Oven", Price = 150, Image = "img.jpg" }
            };

            return Ok(products);
        }
    }
}
