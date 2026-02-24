using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using lesson16.Data;
using lesson16.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace lesson16.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = new List<Product>();

            foreach (var product in _db.Products)
            {
                if (product.IsActive)
                {
                    products.Add(product);
                }
            }

            return Ok(products);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public IActionResult Add(string name, decimal price, int stock)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = name,
                Price = price,
                Stock = stock,
                IsActive = true
            };

            _db.Products.Add(product);
            _db.SaveChanges();

            return Ok("добавил продукт");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("toggle/{id}")]
        public IActionResult Toggle(Guid id)
        {
            Product? foundproduct = null;

            foreach (var p in _db.Products)
            {
                if (p.Id == id)
                {
                    foundproduct = p;
                    break;
                }
            }

            if (foundproduct == null)
            {
                return NotFound("не найдено");
            }


            foundproduct.IsActive = !foundproduct.IsActive;
            _db.SaveChanges();

            return Ok($"Продукт {(foundproduct.IsActive ? "активирован" : "деактивирован")}");
        }


    }
}
