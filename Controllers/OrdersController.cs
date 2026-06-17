using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lesson16.Data;
using lesson16.Models;
using System.Security.Claims;

namespace lesson16.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public OrdersController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(Guid[] productIds)
        {
            if (productIds.Length == 0)
                return BadRequest("не выбраны товары");

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Status = "New",
                Items = new List<OrderItem>()
            };

            foreach (var id in productIds)
            {
                var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

                if (product == null)
                    return BadRequest("неправильныйй товар");

                if (product.Stock <= 0)
                    return BadRequest($"нет в наличии:: {product.Name}");

                order.Items.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });

                product.Stock -= 1;
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            return Ok(order);
        }

        [HttpGet("my")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> MyOrders()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var orders = await _db.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> All()
        {
            var orders = await _db.Orders
                .Include(o => o.Items)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpPost("status/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangeStatus(Guid id, string status)
        {
            var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.Status == "Completed" || order.Status == "Cancelled")
                return BadRequest("финальный статус нельзя изменить");

            order.Status = status;

            await _db.SaveChangesAsync();

            return Ok(order);
        }
    }
}