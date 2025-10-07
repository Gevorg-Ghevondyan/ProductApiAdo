using Microsoft.AspNetCore.Mvc;
using ProductApiAdo.Data;
using ProductApiAdo.Models;
using Microsoft.Data.SqlClient;

namespace ProductApiAdo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly DatabaseHelper _db;

        public ProductsController(DatabaseHelper db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            using var connection = _db.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Products (OwnerId, ProductName, Price, CreatedDate)
                VALUES (@OwnerId, @ProductName, @Price, @CreatedDate);
                SELECT SCOPE_IDENTITY();";

            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OwnerId", product.OwnerId);
            cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

            var newId = Convert.ToInt32(cmd.ExecuteScalar());
            return Ok(new { Id = newId, Message = "Product created successfully." });
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = new List<Product>();

            using var connection = _db.GetConnection();
            connection.Open();

            string query = @"
                SELECT p.Id, p.OwnerId, p.ProductName, p.Price, p.CreatedDate, p.UpdatedDate,
                       u.FirstName AS OwnerFirstName, u.LastName AS OwnerLastName
                FROM Products p
                JOIN Users u ON p.OwnerId = u.Id;";

            using var cmd = new SqlCommand(query, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    OwnerId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    CreatedDate = reader.GetDateTime(4),
                    UpdatedDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    OwnerFirstName = reader.GetString(6),
                    OwnerLastName = reader.GetString(7)
                });
            }

            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            using var connection = _db.GetConnection();
            connection.Open();

            string query = @"
                SELECT p.Id, p.OwnerId, p.ProductName, p.Price, p.CreatedDate, p.UpdatedDate,
                       u.FirstName AS OwnerFirstName, u.LastName AS OwnerLastName
                FROM Products p
                JOIN Users u ON p.OwnerId = u.Id
                WHERE p.Id = @Id;";

            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var product = new Product
                {
                    Id = reader.GetInt32(0),
                    OwnerId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    CreatedDate = reader.GetDateTime(4),
                    UpdatedDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    OwnerFirstName = reader.GetString(6),
                    OwnerLastName = reader.GetString(7)
                };
                return Ok(product);
            }

            return NotFound(new { Message = "Product not found." });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] Product product)
        {
            using var connection = _db.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Products
                SET ProductName = @ProductName,
                    Price = @Price,
                    UpdatedDate = @UpdatedDate
                WHERE Id = @Id;";

            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);

            int row = cmd.ExecuteNonQuery();
            if (row == 0)
                return NotFound(new { Message = "Product not found." });

            return Ok(new { Message = "Product updated successfully." });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            using var connection = _db.GetConnection();
            connection.Open();

            string query = "DELETE FROM Products WHERE Id = @Id;";

            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Id", id);

            int rows = cmd.ExecuteNonQuery();
            if (rows == 0)
                return NotFound(new { Message = "Product not found." });

            return Ok(new { Message = "Product deleted successfully." });
        }
    }
}