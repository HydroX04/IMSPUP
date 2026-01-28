namespace InventorySystem.Classes
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using System.Text;

    public class SqlDatabaseHandler
    {
        private string connectionString;

        // Constructor: Initializes the database handler with a connection string
        public SqlDatabaseHandler(string connString)
        {
            connectionString = connString;
        }

        // Method to retrieve all records from a specified table
        public DataTable SelectFromTable(string tableName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string query = $"SELECT * FROM {tableName}"; // Select all rows from the table
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable); // Fill the data table with results
                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return null; // Return null in case of error
                }
            }
        }

        // Method to insert a new record into the specified table
        public bool InsertIntoTable(string tableName, Dictionary<string, object> columnValues)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    StringBuilder queryBuilder = new StringBuilder();
                    queryBuilder.Append($"INSERT INTO {tableName} (");

                    // Append column names to the query
                    foreach (var column in columnValues.Keys)
                    {
                        queryBuilder.Append($"{column}, ");
                    }
                    queryBuilder.Remove(queryBuilder.Length - 2, 2); // Remove last comma and space
                    queryBuilder.Append(") VALUES (");

                    // Append placeholders for column values
                    foreach (var columnValue in columnValues.Keys)
                    {
                        queryBuilder.Append($"@{columnValue}, ");
                    }
                    queryBuilder.Remove(queryBuilder.Length - 2, 2); // Remove last comma and space
                    queryBuilder.Append(")");

                    SqlCommand command = new SqlCommand(queryBuilder.ToString(), connection);

                    // Add parameters for each column value
                    foreach (var column in columnValues)
                    {
                        command.Parameters.AddWithValue($"@{column.Key}", column.Value);
                    }

                    connection.Open();
                    int result = command.ExecuteNonQuery(); // Execute the insert query
                    return result > 0; // Return true if insertion is successful
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return false; // Return false in case of error
                }
            }
        }

        // Method to update a record in a specified table by Id
        public bool UpdateTable(string tableName, int id, Dictionary<string, object> columnValues)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    StringBuilder queryBuilder = new StringBuilder();
                    queryBuilder.Append($"UPDATE {tableName} SET ");

                    // Append column assignments to the query
                    foreach (var column in columnValues.Keys)
                    {
                        queryBuilder.Append($"{column} = @{column}, ");
                    }
                    queryBuilder.Remove(queryBuilder.Length - 2, 2); // Remove last comma and space
                    queryBuilder.Append($" WHERE Id = @Id"); // Specify where clause based on Id

                    SqlCommand command = new SqlCommand(queryBuilder.ToString(), connection);

                    // Add parameters for each column value
                    foreach (var column in columnValues)
                    {
                        command.Parameters.AddWithValue($"@{column.Key}", column.Value);
                    }
                    command.Parameters.AddWithValue("@Id", id); // Add Id as parameter

                    connection.Open();
                    int result = command.ExecuteNonQuery(); // Execute the update query
                    return result > 0; // Return true if update is successful
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return false; // Return false in case of error
                }
            }
        }

        // Method to select a record from a table based on a specific Id
        public DataTable SelectFromTableById(string tableName, int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string query = $"SELECT * FROM {tableName} WHERE Id = @Id"; // Select row where Id matches
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", id);

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable); // Fill the data table with result

                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return null; // Return null in case of error
                }
            }
        }

        // Method to select a record from a table based on an access token
        public DataTable SelectFromTableByToken(string tableName, string token)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string query = $"SELECT * FROM {tableName} WHERE Access_Token = @Id"; // Select row where token matches
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", token);

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable); // Fill the data table with result

                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return null; // Return null in case of error
                }
            }
        }

        // Method to select a record from a table based on a specific field value (e.g., orderId)
        public DataTable SelectFromTableByField(string tableName, string orderid)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string query = $"SELECT * FROM {tableName} WHERE orderid = @Id"; // Select row where orderid matches
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", orderid);

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable); // Fill the data table with result

                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return null; // Return null in case of error
                }
            }
        }

        // Method to select distinct values from a specific field in the table
        public DataTable SelectFromTableByDistinct(string tableName, string fieldname)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string query = $"SELECT distinct {fieldname} FROM {tableName}"; // Select distinct values from the field
                    SqlCommand command = new SqlCommand(query, connection);

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable); // Fill the data table with result

                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return null; // Return null in case of error
                }
            }
        }
    }
}
