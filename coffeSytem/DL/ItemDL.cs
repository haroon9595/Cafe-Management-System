namespace coffeSytem.DL
{
    using coffeSytem.BL;
    using System.Collections.Generic;
    using System;
    using System.Data.SqlClient;
    using System.Windows.Forms;
    using System.Data;

    public class ItemDL
    {
        private string connectionString = "Data Source=PIRZADAHAROON\\SQLEXPRESS;Initial Catalog=cafe;Integrated Security=True;Encrypt=False";

        public bool AddItem(Item item)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Determine the status based on the stock value
                string status;

                if (item.Stock > 0)
                {
                    status = "Available";
                }
                else
                {
                    status = "Unavailable";
                }

                // Apply discount to price if applicable
                decimal discountedPrice = item.CalculateDiscountedPrice();

                // SQL query to insert item with stock, status, and discounted price
                string query = "INSERT INTO Items (Name, OriginalPrice, DiscountPrice, CategoryName, Stock, Status, Discount) " +
                               "VALUES (@Name, @OriginalPrice, @DiscountPrice, @CategoryName, @Stock, @Status, @Discount)";
                SqlCommand cmd = new SqlCommand(query, connection);

                // Adding parameters for the SQL query
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@OriginalPrice", item.OriginalPrice); // Store the original price
                cmd.Parameters.AddWithValue("@DiscountPrice", discountedPrice); // Store the discounted price
                cmd.Parameters.AddWithValue("@CategoryName", item.Category);
                cmd.Parameters.AddWithValue("@Stock", item.Stock);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Discount", item.Discount); // Add discount parameter

                connection.Open();
                int rows = cmd.ExecuteNonQuery();

                // Return true if the item was added successfully
                return rows > 0;
            }
        }

        public bool DeleteItem(string name)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Items WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Name", name);

                connection.Open();
                int rows = cmd.ExecuteNonQuery();

                return rows > 0;  // Returns true if the item was deleted successfully
            }
        }

        public bool UpdateItem(Item item)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Determine the status based on the stock value
                string status;

                if (item.Stock > 0)
                {
                    status = "Available";
                }
                else
                {
                    status = "Unavailable";
                }
                // Apply discount to price if applicable
                decimal discountedPrice = item.CalculateDiscountedPrice();

                // SQL query to update the item
                string query = "UPDATE Items SET OriginalPrice = @OriginalPrice, DiscountPrice = @DiscountPrice, CategoryName = @CategoryName, Stock = @Stock, Status = @Status, Discount = @Discount " +
                               "WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, connection);

                // Adding parameters for the SQL query
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@OriginalPrice", item.OriginalPrice); // Store the original price
                cmd.Parameters.AddWithValue("@DiscountPrice", discountedPrice); // Store the discounted price
                cmd.Parameters.AddWithValue("@CategoryName", item.Category);
                cmd.Parameters.AddWithValue("@Stock", item.Stock);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Discount", item.Discount); // Add discount parameter

                connection.Open();
                int rows = cmd.ExecuteNonQuery();

                return rows > 0;  // Returns true if the item was updated successfully
            }
        }
        public  List<string> GetAllCategories()
        {
            List<string> categories = new List<string>();
            string query = "SELECT DISTINCT CategoryName FROM Items";

            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    categories.Add(reader.GetString(0));
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return categories;
        }
        public List<Item> GetItemsByCategory(string category)
        {
            List<Item> items = new List<Item>();

            string connectionString = "Data Source=PIRZADAHAROON\\SQLEXPRESS;Initial Catalog=cafe;Integrated Security=True;Encrypt=False"; // Apna connection string yahan lagao

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Items WHERE CategoryName = @Category";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Category", category);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string name = reader["Name"].ToString();
                    decimal price = Convert.ToDecimal(reader["OriginalPrice"]);
                    string categoryName = reader["CategoryName"].ToString();
                    int stock = Convert.ToInt32(reader["Stock"]);
                    decimal discount = Convert.ToDecimal(reader["Discount"]);

                    Item item = new Item( name, price, categoryName, stock, discount);
                    items.Add(item);
                }
            }

            return items;
        }
        public static bool DecreaseStock(string itemName, int quantity)
        {
            string connectionString = "your_connection_string_here";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string checkStockQuery = "SELECT Stock FROM Items WHERE Name = @Name";
                SqlCommand checkCmd = new SqlCommand(checkStockQuery, connection);
                checkCmd.Parameters.AddWithValue("@Name", itemName);

                object result = checkCmd.ExecuteScalar();
                if (result == null) return false;

                int currentStock = Convert.ToInt32(result);
                if (currentStock < quantity) return false;

                string updateStockQuery = "UPDATE Items SET Stock = Stock - @Quantity WHERE Name = @Name";
                SqlCommand updateCmd = new SqlCommand(updateStockQuery, connection);
                updateCmd.Parameters.AddWithValue("@Quantity", quantity);
                updateCmd.Parameters.AddWithValue("@Name", itemName);

                updateCmd.ExecuteNonQuery();
            }

            return true;
        }
        public  DataTable Select()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name, CategoryName, OriginalPrice, DiscountPrice, Stock, RemainingStock, Status FROM Items";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }


        public  void InitializeRemainingStock()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Items SET RemainingStock = Stock WHERE RemainingStock IS NULL";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }


    }
}
