using Microsoft.Data.SqlClient;
using System.Data;
using ProductExcelToSqlAPIusingAngular.Models;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ProductExcelToSqlAPIusingAngular.Services
{
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public int ImportProducts(List<Product> products)
        {
            int totalInserted = 0;
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            foreach (var product in products)
            {
                using SqlCommand cmd = new SqlCommand("ImportProducts", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@ProductCode", product.ProductCode ?? "");

                cmd.Parameters.AddWithValue(
                    "@ProductName", product.ProductName ?? "");

                cmd.Parameters.AddWithValue(
                    "@Category", product.Category ?? "");

                cmd.Parameters.AddWithValue(
                    "@Brand", product.Brand ?? "");

                cmd.Parameters.AddWithValue(
                    "@Price", product.Price);

                cmd.Parameters.AddWithValue(
                    "@Quantity", product.Quantity);

                cmd.Parameters.Add("@ManufacturingDate", SqlDbType.Date)
                    .Value = product.ManufacturingDate.HasValue
                    ? product.ManufacturingDate.Value.Date
                    : DBNull.Value;

                cmd.Parameters.Add("@ExpiryDate", SqlDbType.Date)
                    .Value = product.ExpiryDate.HasValue
                    ? product.ExpiryDate.Value.Date
                    : DBNull.Value;

                cmd.Parameters.AddWithValue(
                    "@Description",
                    product.Description ?? "");

                SqlParameter outputParameter = new SqlParameter(
                    "@InsertedCount", SqlDbType.Int);

                outputParameter.Direction = ParameterDirection.Output;

                cmd.Parameters.Add(outputParameter);

                cmd.ExecuteNonQuery();

                totalInserted = Convert.ToInt32(outputParameter.Value);

            }
            return totalInserted;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            using SqlConnection con = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("GetAllProducts", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(ReadProduct(reader));
            }
            return products;
        }

        public List<Product> GetDuplicateProducts()
        {
            List<Product> products = new List<Product>();
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("GetDuplicateProducts", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(ReadProduct(reader));
            }
            return products;
        }

        public int RemoveDuplicateProducts()
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("RemoveDuplicateProducts", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            object? result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        private Product ReadProduct(SqlDataReader reader)
        {
            return new Product
            {
                ProductID = Convert.ToInt32(reader["ProductID"]),
                ProductCode = reader["ProductCode"].ToString(),
                ProductName = reader["ProductName"].ToString(),
                Category = reader["Category"].ToString(),
                Brand = reader["Brand"].ToString(),
                Price = Convert.ToDecimal(reader["Price"]),
                Quantity = Convert.ToInt32(reader["Quantity"]),

                ManufacturingDate = reader["ManufacturingDate"] == DBNull.Value
                ? null
                : Convert.ToDateTime(reader["ManufacturingDate"]),

                ExpiryDate = reader["ExpiryDate"] == DBNull.Value
                ? null
                : Convert.ToDateTime(reader["ExpiryDate"]),

                Description = reader["Description"].ToString()
            };
        }
    }
}