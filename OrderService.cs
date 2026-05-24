using System.Data;
using Npgsql;

public class OrderService
{
	private readonly string _connectionString;

	public OrderService(string connectionString) => _connectionString = connectionString;

	public DataSet GetOrderCountByCustomer()
	{
		string sql = "SELECT customer_id, COUNT(*) AS order_count FROM orders GROUP BY customer_id";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}

	public DataSet GetCustomerWithMaxOrders()
	{
		string sql = @"SELECT c.* FROM customers c
					   JOIN orders o ON c.id = o.customer_id
					   GROUP BY c.id
					   ORDER BY COUNT(o.id) DESC LIMIT 1";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}

	public DataSet GetOrdersAboveAverageTotalPrice()
	{
		string sql = "SELECT * FROM orders WHERE total_price > (SELECT AVG(total_price) FROM orders)";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}

	public DataSet GetOrdersByCustomer(int customerId)
	{
		string sql = @"SELECT o.*, p.name AS product_name, c.first_name, c.last_name
					   FROM orders o
					   JOIN products p ON o.product_id = p.id
					   JOIN customers c ON o.customer_id = c.id
					   WHERE o.customer_id = @cid";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		cmd.Parameters.Add(new NpgsqlParameter("@cid", NpgsqlTypes.NpgsqlDbType.Integer) { Value = customerId });
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}

	public DataSet GetNewOrdersSortedByDate()
	{
		string sql = "SELECT * FROM orders WHERE status = 'новый' ORDER BY order_date";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}

	public DataSet GetTotalOrderValueByCustomer()
	{
		string sql = @"SELECT c.first_name, c.last_name, SUM(o.total_price) AS total_value
					   FROM customers c
					   JOIN orders o ON c.id = o.customer_id
					   GROUP BY c.id, c.first_name, c.last_name";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}

	public DataSet GetProductOrderStatistics()
	{
		string sql = @"SELECT p.name, COUNT(o.id) AS order_count, COALESCE(SUM(o.total_price),0) AS revenue
					   FROM products p
					   LEFT JOIN orders o ON p.id = o.product_id
					   GROUP BY p.id, p.name";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}

	public int AddOrder(Orders order)
	{
		string sql = @"INSERT INTO orders (customer_id, product_id, order_date, quantity, total_price, status)
					   VALUES (@customer_id, @product_id, @order_date, @quantity, @total_price, @status)";
		using var conn = new NpgsqlConnection(_connectionString);
		conn.Open();
		using var cmd = new NpgsqlCommand(sql, conn);
		cmd.Parameters.Add(new NpgsqlParameter("@customer_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = order.CustomerId });
		cmd.Parameters.Add(new NpgsqlParameter("@product_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = order.ProductId });
		cmd.Parameters.Add(new NpgsqlParameter("@order_date", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = order.OrderDate });
		cmd.Parameters.Add(new NpgsqlParameter("@quantity", NpgsqlTypes.NpgsqlDbType.Integer) { Value = order.Quantity });
		cmd.Parameters.Add(new NpgsqlParameter("@total_price", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = order.TotalPrice });
		cmd.Parameters.Add(new NpgsqlParameter("@status", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object?)order.Status ?? DBNull.Value });
		return cmd.ExecuteNonQuery();
	}

	public int UpdateOrder(Orders order)
	{
		string sql = @"UPDATE orders SET customer_id = @customer_id, product_id = @product_id, order_date = @order_date,
					   quantity = @quantity, total_price = @total_price, status = @status WHERE id = @id";
		using var conn = new NpgsqlConnection(_connectionString);
		conn.Open();
		using var cmd = new NpgsqlCommand(sql, conn);
		cmd.Parameters.Add(new NpgsqlParameter("@customer_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = order.CustomerId });
		cmd.Parameters.Add(new NpgsqlParameter("@product_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = order.ProductId });
		cmd.Parameters.Add(new NpgsqlParameter("@order_date", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = order.OrderDate });
		cmd.Parameters.Add(new NpgsqlParameter("@quantity", NpgsqlTypes.NpgsqlDbType.Integer) { Value = order.Quantity });
		cmd.Parameters.Add(new NpgsqlParameter("@total_price", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = order.TotalPrice });
		cmd.Parameters.Add(new NpgsqlParameter("@status", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object?)order.Status ?? DBNull.Value });
		cmd.Parameters.Add(new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = order.Id });
		return cmd.ExecuteNonQuery();
	}

	public int DeleteOrder(int id)
	{
		string sql = "DELETE FROM orders WHERE id = @id";
		using var conn = new NpgsqlConnection(_connectionString);
		conn.Open();
		using var cmd = new NpgsqlCommand(sql, conn);
		cmd.Parameters.Add(new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = id });
		return cmd.ExecuteNonQuery();
	}

	public DataSet GetOrderById(int id)
	{
		string sql = "SELECT * FROM orders WHERE id = @id";
		using var conn = new NpgsqlConnection(_connectionString);
		using var cmd = new NpgsqlCommand(sql, conn);
		cmd.Parameters.Add(new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = id });
		using var da = new NpgsqlDataAdapter(cmd);
		var ds = new DataSet();
		da.Fill(ds);
		return ds;
	}
}
