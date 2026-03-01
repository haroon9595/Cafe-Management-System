using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace coffeSytem.DL
{
    public class OrderDL
    {
        private static string connectionString = "Data Source=PIRZADAHAROON\\SQLEXPRESS;Initial Catalog=cafe;Integrated Security=True;Encrypt=False";

        public static int SaveOrder(decimal totalAmount)
        {
            int orderId = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Orders (TotalAmount) OUTPUT INSERTED.OrderID VALUES (@TotalAmount)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                orderId = (int)cmd.ExecuteScalar();
            }
            return orderId;
        }

        public static void SaveOrderDetail(int orderId, int itemId, int quantity, decimal price)
        {
            decimal subTotal = quantity * price;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO OrderDetails (OrderID, ItemID, Quantity, UnitPrice, SubTotal)
                                 VALUES (@OrderID, @ItemID, @Quantity, @UnitPrice, @SubTotal)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.Parameters.AddWithValue("@ItemID", itemId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", price);
                cmd.Parameters.AddWithValue("@SubTotal", subTotal);
                cmd.ExecuteNonQuery();
            }
        }

        public static void DecreaseStock(int itemId, int quantity)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string updateRemainingStockQuery = "UPDATE Items SET RemainingStock = RemainingStock - @Quantity WHERE Id = @ItemId";

                SqlCommand cmd = new SqlCommand(updateRemainingStockQuery, conn);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@itemID", itemId);
                cmd.ExecuteNonQuery();
            }

        }
        public static int GetItemIdByName(string name)
        {
            int itemId = -1;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id FROM Items WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    itemId = Convert.ToInt32(reader["Id"]);
                }
            }
            return itemId;
        }
        public static int GetRemainingStockByName(string itemName)
        {
            int stock = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT RemainingStock FROM Items WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", itemName);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    stock = Convert.ToInt32(result);
                }
            }
            return stock;
        }


    }
}
