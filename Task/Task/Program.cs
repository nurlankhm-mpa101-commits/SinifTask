namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Category pizzaCat = new Category(1, "Pizza", "Italian Pizzas");
            Category drinkCat = new Category(2, "Drink", "Beverages");


            Dish margherita = new Dish(1, "Margherita", 10.5, pizzaCat);
            Dish pepperoni = new Dish(2, "Pepperoni", 12.0, pizzaCat);
            Dish cola = new Dish(3, "Coca-Cola", 2.5, drinkCat);


            pizzaCat.Dishes = new Dish[] { margherita, pepperoni };
            drinkCat.Dishes = new Dish[] { cola };


            Restaurant rest = new Restaurant("Food Corner", "Baku, Azerbaijan");


            rest.AddDish(margherita);
            rest.AddDish(pepperoni);
            rest.AddDish(cola);


            Dish[] pizzaDishes = Dish.FindDishesByCategory(rest.Menu, pizzaCat);
            Console.WriteLine("Pizza Menu:");
            for (int i = 0; i < pizzaDishes.Length; i++)
            {
                Console.WriteLine("- " + pizzaDishes[i].Name + " (" + pizzaDishes[i].Price + " AZN)");
            }


            Order order1 = new Order(1, new Dish[] { margherita, cola });
            rest.PlaceOrder(order1);

            Order order2 = new Order(2, new Dish[] { pepperoni, cola });
            rest.PlaceOrder(order2);


            Order foundOrder = rest.GetOrderById(2);
            if (foundOrder != null)
            {
                Console.WriteLine("\nOrder #" + foundOrder.Id + " found, total: " + foundOrder.TotalAmount + " AZN");
            }

            Console.WriteLine("\nFull Menu:");
            for (int i = 0; i < rest.Menu.Length; i++)
            {
                Console.WriteLine("- " + rest.Menu[i].Name + " (" + rest.Menu[i].Category.Name + ") - " + rest.Menu[i].Price + " AZN");
            }

        }
    }
}
class Category
{
    public int Id;
    public string Name;
    public string Description;
    public Dish[] Dishes;

    public Category(int id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }
}


class Dish
{
    public int Id;
    public string Name;
    public double Price;
    public Category Category;

    public Dish(int id, string name, double price, Category category)
    {
        Id = id;
        Name = name;
        Price = price;
        Category = category;
    }


    public static Dish[] FindDishesByCategory(Dish[] dishes, Category category)
    {
        int count = 0;
        for (int i = 0; i < dishes.Length; i++)
        {
            if (dishes[i].Category == category)
            {
                count++;
            }
        }

        Dish[] result = new Dish[count];
        int index = 0;
        for (int i = 0; i < dishes.Length; i++)
        {
            if (dishes[i].Category == category)
            {
                result[index] = dishes[i];
                index++;
            }
        }
        return result;
    }


    public static Dish[] FindDishesByCategoryId(Dish[] dishes, int categoryId)
    {
        int count = 0;
        for (int i = 0; i < dishes.Length; i++)
        {
            if (dishes[i].Category != null && dishes[i].Category.Id == categoryId)
            {
                count++;
            }
        }

        Dish[] result = new Dish[count];
        int index = 0;
        for (int i = 0; i < dishes.Length; i++)
        {
            if (dishes[i].Category != null && dishes[i].Category.Id == categoryId)
            {
                result[index] = dishes[i];
                index++;
            }
        }
        return result;
    }
}

class Order
{
    public int Id;
    public Dish[] Dishes;
    public double TotalAmount;

    public Order(int id, Dish[] dishes)
    {
        Id = id;
        Dishes = dishes;

        double total = 0;
        for (int i = 0; i < dishes.Length; i++)
        {
            total += dishes[i].Price;
        }
        TotalAmount = total;
    }
}


class Restaurant
{
    public string Name;
    public string Address;
    public Dish[] Menu;
    public Order[] Orders;

    public Restaurant(string name, string address)
    {
        Name = name;
        Address = address;
        Menu = new Dish[0];
        Orders = new Order[0];
    }


    public void AddDish(Dish dish)
    {
        Dish[] newMenu = new Dish[Menu.Length + 1];
        for (int i = 0; i < Menu.Length; i++)
        {
            newMenu[i] = Menu[i];
        }
        newMenu[newMenu.Length - 1] = dish;
        Menu = newMenu;
    }


    public void PlaceOrder(Order order)
    {
        Order[] newOrders = new Order[Orders.Length + 1];
        for (int i = 0; i < Orders.Length; i++)
        {
            newOrders[i] = Orders[i];
        }
        newOrders[newOrders.Length - 1] = order;
        Orders = newOrders;
    }


    public Order GetOrderById(int orderId)
    {
        for (int i = 0; i < Orders.Length; i++)
        {
            if (Orders[i].Id == orderId)
            {
                return Orders[i];
            }
        }
        return null;
    }
}