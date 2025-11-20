using System;
using System.Collections.Generic;
using System.Linq;

namespace BlazingPizza.Model
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime CreatedTime { get; set; }

        public Address DeliveryAddress { get; set; } = new Address();

        public List<Pizza> Pizzas { get; set; } = new List<Pizza>();

        public decimal GetTotalPrice()
        {
            return Pizzas.Sum(p => p.GetTotalPrice());
        }

        public string GetFormattedTotalPrice() =>
            GetTotalPrice().ToString("0.00");
    }
}
