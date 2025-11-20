using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazingPizza.Data;
using BlazingPizza.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : Controller
    {
        private readonly PizzaStoreContext _db;

        public OrdersController(PizzaStoreContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderWithStatus>>> GetOrders()
        {
            var orders = await _db.Orders
                .Include(o => o.Pizzas).ThenInclude(p => p.Special)
                .Include(o => o.Pizzas).ThenInclude(p => p.Toppings)
                    .ThenInclude(t => t.Topping)
                .OrderByDescending(o => o.CreatedTime)
                .ToListAsync();

            return orders.Select(o => OrderWithStatus.FromOrder(o)).ToList();
        }

        [HttpGet("{orderId}")]
        public async Task<ActionResult<OrderWithStatus>> GetOrderWithStatus(int orderId)
        {
            var order = await _db.Orders
                .Include(o => o.Pizzas).ThenInclude(p => p.Special)
                .Include(o => o.Pizzas).ThenInclude(p => p.Toppings)
                    .ThenInclude(t => t.Topping)
                .SingleOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                return NotFound();
            }

            return OrderWithStatus.FromOrder(order);
        }

        [HttpPost]
        public async Task<ActionResult<int>> PlaceOrder([FromBody] Order order)
        {
            order.CreatedTime = DateTime.Now;

            foreach (var pizza in order.Pizzas)
            {
                var special = await _db.Specials
                    .SingleOrDefaultAsync(s => s.Id == pizza.PizzaSpecialId);

                if (special == null)
                {
                    return BadRequest("Pizza special no longer available.");
                }

                pizza.Special = special;

                var toppingIds = pizza.Toppings.Select(t => t.ToppingId).ToList();

                var toppings = await _db.Toppings
                    .Where(t => toppingIds.Contains(t.Id))
                    .ToListAsync();

                if (toppings.Count != toppingIds.Count)
                {
                    return BadRequest("One or more toppings are no longer available.");
                }

                foreach (var pizzaTopping in pizza.Toppings)
                {
                    pizzaTopping.Topping = toppings
                        .Single(t => t.Id == pizzaTopping.ToppingId);
                }
                pizza.Order = order;
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            return order.OrderId;
        }
    }
}
