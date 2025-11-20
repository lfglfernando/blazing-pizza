using System.Collections.Generic;
using BlazingPizza.Model;

namespace BlazingPizza.Services
{
    public class OrderState
    {
        public Order Order { get; private set; } = new Order();

        public bool ShowingConfigureDialog { get; private set; }

        public Pizza? ConfiguringPizza { get; private set; }

        public void ShowConfigurePizzaDialog(PizzaSpecial special)
        {
            ConfiguringPizza = new Pizza
            {
                Special = special,
                PizzaSpecialId = special.Id,
                Size = Pizza.DefaultSize,
                Toppings = new List<PizzaTopping>()
            };

            ShowingConfigureDialog = true;
        }

        public void CancelConfigurePizzaDialog()
        {
            ConfiguringPizza = null;
            ShowingConfigureDialog = false;
        }

        public void ConfirmConfigurePizzaDialog()
        {
            if (ConfiguringPizza is null)
            {
                return;
            }

            Order.Pizzas.Add(ConfiguringPizza);
            ConfiguringPizza = null;
            ShowingConfigureDialog = false;
        }

        public void RemovePizza(Pizza pizza)
        {
            Order.Pizzas.Remove(pizza);
        }

        public void ResetOrder()
        {
            Order = new Order();
            ConfiguringPizza = null;
            ShowingConfigureDialog = false;
        }
    }
}
