using System;
using System.Collections.Generic;

namespace BlazingPizza.Model
{
    public class OrderWithStatus
    {
        public int OrderId { get; set; }
        public string StatusText { get; set; } = "";
        public bool IsDelivered { get; set; }
        public DateTime CreatedTime { get; set; }
        public decimal TotalPrice { get; set; }

        public List<Pizza> Pizzas { get; set; } = new List<Pizza>();

        public Order Order { get; set; } = default!;

        public static OrderWithStatus FromOrder(Order order)
        {
            return new OrderWithStatus
            {
                OrderId = order.OrderId,
                CreatedTime = order.CreatedTime,
                TotalPrice = order.GetTotalPrice(),
                StatusText = "Preparando",
                IsDelivered = false,
                Pizzas = order.Pizzas,
                Order = order
            };
        }
    }
}
