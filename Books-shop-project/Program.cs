using Microsoft.Data.SqlClient;

const string connectionString = @"Server=.\SQLEXPRESS;Database=books_shop_db;Trusted_Connection=True;Encrypt=False;";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    try {
        connection.Open();
        Console.WriteLine("Connection to the database is successful");
    } catch (Exception ex) {
        Console.WriteLine($"Error occured while connection to the database: {ex.Message}");
    } finally {
        if (connection.State == System.Data.ConnectionState.Open) {
            connection.Close();
            connection.Dispose();
            Console.WriteLine("Connection to the database is closed");
        }
    }
};
