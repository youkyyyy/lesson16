using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lesson16.Data;
using lesson16.Models;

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
        public async Task<IActionResult> GetAll()
        {
            var items = await _db.Products
                .Where(p => p.IsActive)
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(Product product)
        {
            product.Id = Guid.NewGuid();
            product.IsActive = true;

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return Ok(product);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, Product updated)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound("товар не найден");

            product.Name = updated.Name;
            product.Price = updated.Price;
            product.Stock = updated.Stock;

            await _db.SaveChangesAsync();

            return Ok(product);
        }

        [HttpPost("toggle/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Toggle(Guid id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound("товар не найден");

            product.IsActive = !product.IsActive;

            await _db.SaveChangesAsync();

            return Ok(product);
        }
    }
}