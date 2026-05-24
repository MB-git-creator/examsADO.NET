using System.Data;
using Npgsql;

public class CustomerService
{
    private readonly string _connectionString;

    public CustomerService(string connectionString) => _connectionString = connectionString;

    public DataSet GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        string sql = "SELECT * FROM customers WHERE registration_date BETWEEN @start AND @end ORDER BY registration_date";
        using var conn = new NpgsqlConnection(_connectionString);
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.Add(new NpgsqlParameter("@start", NpgsqlTypes.NpgsqlDbType.Date) { Value = startDate.Date });
        cmd.Parameters.Add(new NpgsqlParameter("@end", NpgsqlTypes.NpgsqlDbType.Date) { Value = endDate.Date });
        using var da = new NpgsqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    
    public int AddCustomer(Customers customer)
    {
        string sql = @"INSERT INTO customers (first_name, last_name, email, phone, address, registration_date)
                       VALUES (@first_name, @last_name, @email, @phone, @address, @registration_date)";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@first_name", NpgsqlTypes.NpgsqlDbType.Varchar, customer.FirstName ?? string.Empty);
        cmd.Parameters.AddWithValue("@last_name", NpgsqlTypes.NpgsqlDbType.Varchar, customer.LastName ?? string.Empty);
        cmd.Parameters.AddWithValue("@email", NpgsqlTypes.NpgsqlDbType.Varchar, customer.Email ?? string.Empty);
        cmd.Parameters.AddWithValue("@phone", NpgsqlTypes.NpgsqlDbType.Varchar, customer.Phone ?? string.Empty);
        cmd.Parameters.AddWithValue("@address", NpgsqlTypes.NpgsqlDbType.Varchar, customer.Address ?? string.Empty);
        cmd.Parameters.AddWithValue("@registration_date", NpgsqlTypes.NpgsqlDbType.Date, customer.RegistrationDate);
        return cmd.ExecuteNonQuery();
    }

    public int UpdateCustomer(Customers customer)
    {
        string sql = @"UPDATE customers SET first_name=@first_name, last_name=@last_name, email=@email,
                       phone=@phone, address=@address, registration_date=@registration_date WHERE id=@id";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@first_name", NpgsqlTypes.NpgsqlDbType.Varchar, customer.FirstName ?? string.Empty);
        cmd.Parameters.AddWithValue("@last_name", NpgsqlTypes.NpgsqlDbType.Varchar, customer.LastName ?? string.Empty);
        cmd.Parameters.AddWithValue("@email", NpgsqlTypes.NpgsqlDbType.Varchar, customer.Email ?? string.Empty);
        cmd.Parameters.AddWithValue("@phone", NpgsqlTypes.NpgsqlDbType.Varchar, customer.Phone ?? string.Empty);
        cmd.Parameters.AddWithValue("@address", NpgsqlTypes.NpgsqlDbType.Varchar, customer.Address ?? string.Empty);
        cmd.Parameters.AddWithValue("@registration_date", NpgsqlTypes.NpgsqlDbType.Date, customer.RegistrationDate);
        cmd.Parameters.AddWithValue("@id", NpgsqlTypes.NpgsqlDbType.Integer, customer.Id);
        return cmd.ExecuteNonQuery();
    }

    public int DeleteCustomer(int id)
    {
        string sql = "DELETE FROM customers WHERE id = @id";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", NpgsqlTypes.NpgsqlDbType.Integer, id);
        return cmd.ExecuteNonQuery();
    }

    public DataSet GetCustomerById(int id)
    {
        string sql = "SELECT * FROM customers WHERE id = @id";
        using var conn = new NpgsqlConnection(_connectionString);
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", NpgsqlTypes.NpgsqlDbType.Integer, id);
        using var da = new NpgsqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    public List<Customers> GetAllCustomers()
    {
        var list = new List<Customers>();
        string sql = "SELECT id, first_name, last_name, email, phone, address, registration_date FROM customers";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var c = new Customers
            {
                Id = reader.GetInt32(0),
                FirstName = reader.IsDBNull(1) ? null : reader.GetString(1),
                LastName = reader.IsDBNull(2) ? null : reader.GetString(2),
                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                Address = reader.IsDBNull(5) ? null : reader.GetString(5),
                RegistrationDate = reader.GetDateTime(6)
            };
            list.Add(c);
        }
        return list;
    }
}
