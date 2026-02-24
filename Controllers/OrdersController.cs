using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using lesson16.Data;
using lesson16.Models;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;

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

        [Authorize(Roles = "Customer")]
        [HttpPost("create")]
        public IActionResult Create(Guid[] productIds)
        {
            if (productIds.Length == 0)
            {
                return BadRequest("нужно выбрать хотя бы один товар");
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "")
            };

            foreach (var id in productIds)
            {
                Product? foundProduct = null;

                foreach (var p in _db.Products)
                {
                    if (p.Id == id && p.IsActive)
                    {
                        foundProduct = p;
                        break;
                    }
                }

                if (foundProduct == null)
                {
                    return BadRequest("товар не найден или не активен");
                }

                if (foundProduct.Stock <= 0)
                {
                    return BadRequest($"товара '{foundProduct.Name}' нет в наличии");
                }

                var item = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = foundProduct.Id,
                    ProductName = foundProduct.Name,
                    Price = foundProduct.Price,
                    Quantity = 1
                };

                order.Items.Add(item);

                foundProduct.Stock -= 1;
            }

            _db.Orders.Add(order);
            _db.SaveChanges();

            return Ok($"заказ {order.Id} создан, товаров: {order.Items.Count}");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public IActionResult AllOrders()
        {
            var orders = new List<Order>();
            foreach (var o in _db.Orders)
            {
                orders.Add(o);
            }
            return Ok(orders);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("status/{orderId}")]
        public IActionResult ChangeStatus(Guid orderId, string status)
        {
            Order? foundOrder = null;

            foreach (var o in _db.Orders)
            {
                if (o.Id == orderId)
                {
                    foundOrder = o;
                    break;
                }
            }

            if (foundOrder == null)
            {
                return NotFound("Заказ не найден");
            }

            if (foundOrder.Status == "Completed" || foundOrder.Status == "Cancelled")
            {
                return BadRequest("Нельзя изменить финальный статус");
            }

            if (status != "New" && status != "Processing" && status != "Completed" && status != "Cancelled")
            {
                return BadRequest("Недопустимый статус");
            }

            foundOrder.Status = status;
            _db.SaveChanges();

            return Ok($"Статус заказа {orderId} изменён на {status}");
        }

    }
}
