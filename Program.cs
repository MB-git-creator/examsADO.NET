using System.Data;

class Program
{
    static void Main()
    {
        var conn = Environment.GetEnvironmentVariable("CONN_STR");
        if (string.IsNullOrEmpty(conn))
        {
            Console.WriteLine("Установите переменную окружения CONN_STR с строкой подключения к PostgreSQL.");
            return;
        }

        var productService = new ProductService(conn);
        var customerService = new CustomerService(conn);
        var orderService = new OrderService(conn);

        Console.WriteLine(" Все товары (DataReader) ");
        List<Products> products = productService.GetAllProducts();
        foreach (var p in products)
            Console.WriteLine($"{p.Id}: {p.Name} - {p.Price} ({p.Category})");

        Console.WriteLine("\n Товары из категории 'Category A' (DataSet) ");
        var dsCat = productService.GetProductsByCategory("Category A");
        if (dsCat.Tables.Count > 0)
        {
            foreach (DataRow r in dsCat.Tables[0].Rows)
                Console.WriteLine($"{r["id"]}: {r["name"]} - {r["price"]}");
        }

        Console.WriteLine("\n Уникальные производители ");
        var dsMan = productService.GetUniqueManufacturers();
        if (dsMan.Tables.Count > 0)
            foreach (DataRow r in dsMan.Tables[0].Rows)
                Console.WriteLine(r[0]?.ToString());

        Console.WriteLine("\n Клиенты, зарегистрированные между 2024-01-01 и 2024-12-31 ");
        var dsCust = customerService.GetCustomersRegisteredBetween(DateTime.Parse("2024-01-01"), DateTime.Parse("2024-12-31"));
        if (dsCust.Tables.Count > 0)
            foreach (DataRow r in dsCust.Tables[0].Rows)
                Console.WriteLine($"{r["id"]}: {r["first_name"]} {r["last_name"]} - {r["registration_date"]}");

        Console.WriteLine("\n Количество заказов по клиенту ");
        var d1 = orderService.GetOrderCountByCustomer();
        if (d1.Tables.Count > 0)
            foreach (DataRow r in d1.Tables[0].Rows)
                Console.WriteLine($"Customer {r["customer_id"]}: {r["order_count"]}");

        Console.WriteLine("\n Клиент с максимальным числом заказов ");
        var d2 = orderService.GetCustomerWithMaxOrders();
        if (d2.Tables.Count > 0 && d2.Tables[0].Rows.Count > 0)
        {
            var r = d2.Tables[0].Rows[0];
            Console.WriteLine($"{r["id"]}: {r["first_name"]} {r["last_name"]}");
        }

        Console.WriteLine("\n Заказы выше среднего ");
        var d3 = orderService.GetOrdersAboveAverageTotalPrice();
        if (d3.Tables.Count > 0)
            foreach (DataRow r in d3.Tables[0].Rows)
                Console.WriteLine($"Order {r["id"]} - {r["total_price"]}");

        Console.WriteLine("\n Сводная статистика по товарам ");
        var d4 = orderService.GetProductOrderStatistics();
        if (d4.Tables.Count > 0)
            foreach (DataRow r in d4.Tables[0].Rows)
                Console.WriteLine($"{r["name"]}: orders={r["order_count"]}, revenue={r["revenue"]}");
    }
}
