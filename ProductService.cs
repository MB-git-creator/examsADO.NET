using System.Data;
using Npgsql;

public class ProductService
{
    private readonly string _connectionString;

    public ProductService(string connectionString) => _connectionString = connectionString;

    public DataSet GetProductsByCategory(string category)
    {
        string sql = "SELECT * FROM products WHERE category = @category";
        using var conn = new NpgsqlConnection(_connectionString);
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.Add(new NpgsqlParameter("@category", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = category });
        using var da = new NpgsqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    
    public int AddProduct(Products product)
    {
        string sql = @"INSERT INTO products (name, description, price, category, stock_quantity, manufacturer)
                       VALUES (@name, @description, @price, @category, @stock_quantity, @manufacturer)";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", NpgsqlTypes.NpgsqlDbType.Varchar, product.Name ?? string.Empty);
        cmd.Parameters.AddWithValue("@description", NpgsqlTypes.NpgsqlDbType.Text, product.Description ?? string.Empty);
        cmd.Parameters.AddWithValue("@price", NpgsqlTypes.NpgsqlDbType.Numeric, product.Price);
        cmd.Parameters.AddWithValue("@category", NpgsqlTypes.NpgsqlDbType.Varchar, product.Category ?? string.Empty);
        cmd.Parameters.AddWithValue("@stock_quantity", NpgsqlTypes.NpgsqlDbType.Integer, product.StockQuantity);
        cmd.Parameters.AddWithValue("@manufacturer", NpgsqlTypes.NpgsqlDbType.Varchar, product.Manufacturer ?? string.Empty);
        return cmd.ExecuteNonQuery();
    }

    public int UpdateProduct(Products product)
    {
        string sql = @"UPDATE products SET name=@name, description=@description, price=@price, category=@category,
                       stock_quantity=@stock_quantity, manufacturer=@manufacturer WHERE id=@id";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", NpgsqlTypes.NpgsqlDbType.Varchar, product.Name ?? string.Empty);
        cmd.Parameters.AddWithValue("@description", NpgsqlTypes.NpgsqlDbType.Text, product.Description ?? string.Empty);
        cmd.Parameters.AddWithValue("@price", NpgsqlTypes.NpgsqlDbType.Numeric, product.Price);
        cmd.Parameters.AddWithValue("@category", NpgsqlTypes.NpgsqlDbType.Varchar, product.Category ?? string.Empty);
        cmd.Parameters.AddWithValue("@stock_quantity", NpgsqlTypes.NpgsqlDbType.Integer, product.StockQuantity);
        cmd.Parameters.AddWithValue("@manufacturer", NpgsqlTypes.NpgsqlDbType.Varchar, product.Manufacturer ?? string.Empty);
        cmd.Parameters.AddWithValue("@id", NpgsqlTypes.NpgsqlDbType.Integer, product.Id);
        return cmd.ExecuteNonQuery();
    }

    public int DeleteProduct(int id)
    {
        string sql = "DELETE FROM products WHERE id = @id";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", NpgsqlTypes.NpgsqlDbType.Integer, id);
        return cmd.ExecuteNonQuery();
    }

    public DataSet GetProductById(int id)
    {
        string sql = "SELECT * FROM products WHERE id = @id";
        using var conn = new NpgsqlConnection(_connectionString);
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", NpgsqlTypes.NpgsqlDbType.Integer, id);
        using var da = new NpgsqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }

    public List<Products> GetAllProducts()
    {
        var list = new List<Products>();
        string sql = "SELECT id, name, description, price, category, stock_quantity, manufacturer FROM products";
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var p = new Products
            {
                Id = reader.GetInt32(0),
                Name = reader.IsDBNull(1) ? null : reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                Price = reader.GetDecimal(3),
                Category = reader.IsDBNull(4) ? null : reader.GetString(4),
                StockQuantity = reader.GetInt32(5),
                Manufacturer = reader.IsDBNull(6) ? null : reader.GetString(6)
            };
            list.Add(p);
        }
        return list;
    }

    public DataSet GetUniqueManufacturers()
    {
        string sql = "SELECT DISTINCT manufacturer FROM products";
        using var conn = new NpgsqlConnection(_connectionString);
        using var cmd = new NpgsqlCommand(sql, conn);
        using var da = new NpgsqlDataAdapter(cmd);
        var ds = new DataSet();
        da.Fill(ds);
        return ds;
    }
}
