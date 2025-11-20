using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace BlazingPizza.Model
{
    public class Pizza
    {
        public const int DefaultSize = 12;
        public const int MinimumSize = 9;
        public const int MaximumSize = 17;

        public int Id { get; set; }

        public int OrderId { get; set; }

        [JsonIgnore]
        public Order? Order { get; set; }

        public int PizzaSpecialId { get; set; }
        public PizzaSpecial Special { get; set; } = default!;

        public int Size { get; set; } = DefaultSize;

        public List<PizzaTopping> Toppings { get; set; } = new();

        public decimal GetTotalPrice() =>
            ((decimal)Size / DefaultSize) * Special.BasePrice
            + Toppings.Sum(t => t.Topping.Price);

        public string GetFormattedTotalPrice() => GetTotalPrice().ToString("0.00");
    }
}
