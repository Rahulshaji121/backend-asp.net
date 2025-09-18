using Microsoft.AspNetCore.Mvc;
using ProductAPI.Models;

namespace ProductAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Mobile",Category="Technology", Price = 950, Image = "img.jpg",IsInStock = true },
            new Product { Id = 2, Name = "Laptop", Category="Technology", Price = 650, Image = "img.jpg" ,IsInStock = true},
            new Product { Id = 3, Name = "Headphones", Category="Technology",Price = 250, Image = "img.jpg",IsInStock = true },
            new Product { Id = 4, Name = "Tablet", Category="Technology",Price = 100, Image = "img.jpg",IsInStock = true },
            new Product { Id = 5, Name = "Smart Watch",Category="Technology", Price = 550, Image = "img.jpg" ,IsInStock = true},
            new Product { Id = 6, Name = "Camera",Category="Technology", Price = 850, Image = "img.jpg",IsInStock = true },
            new Product { Id = 7, Name = "TV",Category="Technology", Price = 300, Image = "img.jpg",IsInStock = true },
            new Product { Id = 8, Name = "Keyboard",Category="Technology", Price = 150, Image = "img.jpg",IsInStock = true },
            new Product { Id = 9, Name = "Mouse",Category="Technology", Price = 200, Image = "img.jpg" ,IsInStock = true},
            new Product { Id = 10, Name = "Monitor",Category="Technology", Price = 400, Image = "img.jpg",IsInStock = true },
            new Product { Id = 11, Name = "Speaker",Category="Technology", Price = 750, Image = "img.jpg" ,IsInStock = true},
            new Product { Id = 12, Name = "Router",Category="Technology", Price = 400, Image = "img.jpg",IsInStock = true },
            new Product { Id = 13, Name = "Charger",Category="Technology", Price = 850, Image = "img.jpg" ,IsInStock = true},
            new Product { Id = 14, Name = "Power Bank",Category="Technology", Price = 600, Image = "img.jpg" ,IsInStock = true},
            new Product { Id = 15, Name = "Air Conditioner",Category="Electronics", Price = 350, Image = "img.jpg",IsInStock = true },
            new Product { Id = 16, Name = "Fan",Category="Electronics", Price = 300, Image = "img.jpg" ,IsInStock = false},
            new Product { Id = 17, Name = "Washing Machine",Category="Electronics", Price = 1000, Image = "img.jpg",IsInStock = true },
            new Product { Id = 18, Name = "Refrigerator",Category="Electronics", Price = 500, Image = "img.jpg",IsInStock = false },
            new Product { Id = 19, Name = "Microwave",Category="Electronics", Price = 250, Image = "img.jpg",IsInStock = false },
            new Product { Id = 20, Name = "Oven",Category="Electronics", Price = 150, Image = "img.jpg",IsInStock = true }
        };

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(products);
        }

        // ✅ New endpoint: Get related products
        [HttpGet("{id}/related")]
        public IActionResult GetRelatedProducts(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound(new { message = "Product not found" });

            var related = products
                .Where(p => p.Category == product.Category && p.Id != id)
                .Take(4) // only 4 related products
                .ToList();

            return Ok(related);
        }
    }
}
