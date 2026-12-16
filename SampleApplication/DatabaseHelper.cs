
using Microsoft.Data.Sqlite; // Provides SQLite database functionality.

namespace HospitalityDemo
{
    // Central helper class for all database operations.
    public static class DatabaseHelper
    {
        // Stores the SQLite database connection details.
        private static readonly string connectionString =
            "Data Source=hospitality.db";

        // Creates the database, table and initial sample records.
        public static void InitializeDatabase()
        {
            // Open a connection to the SQLite database.
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // Create the Sales table if it does not already exist.
            string createTable = @"
                CREATE TABLE IF NOT EXISTS Sales (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    BillId TEXT NOT NULL UNIQUE,
                    BusinessDate TEXT NOT NULL,
                    Outlet TEXT NOT NULL,
                    Item TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    Amount REAL NOT NULL,
                    CreatedAt TEXT NOT NULL
                );";

            using var command = new SqliteCommand(createTable, connection);
            command.ExecuteNonQuery();

            // Check whether the original sample records have already been inserted.
            string checkData = "SELECT COUNT(*) FROM Sales;";

            using var checkCommand = new SqliteCommand(checkData, connection);
            long recordCount = (long)checkCommand.ExecuteScalar();

            // Seed the original records only when the table is empty.
            if (recordCount == 0)
            {
                SeedSampleData(connection);
            }
        }

        // Inserts the original six synthetic sales records into SQLite.
        private static void SeedSampleData(SqliteConnection connection)
        {
            // Use a transaction so all six records are inserted together.
            using var transaction = connection.BeginTransaction();

            string insertQuery = @"
                INSERT INTO Sales
                (BillId, BusinessDate, Outlet, Item, Category,
                 Quantity, UnitPrice, Amount, CreatedAt)
                VALUES
                (@BillId, @BusinessDate, @Outlet, @Item, @Category,
                 @Quantity, @UnitPrice, @Amount, @CreatedAt);";

            // Prepare the insert command.
            using var command = new SqliteCommand(insertQuery, connection, transaction);

            // Add parameters to safely insert record values.
            command.Parameters.Add("@BillId", SqliteType.Text);
            command.Parameters.Add("@BusinessDate", SqliteType.Text);
            command.Parameters.Add("@Outlet", SqliteType.Text);
            command.Parameters.Add("@Item", SqliteType.Text);
            command.Parameters.Add("@Category", SqliteType.Text);
            command.Parameters.Add("@Quantity", SqliteType.Integer);
            command.Parameters.Add("@UnitPrice", SqliteType.Real);
            command.Parameters.Add("@Amount", SqliteType.Real);
            command.Parameters.Add("@CreatedAt", SqliteType.Text);

            // Common timestamp for the initial sample records.
            string createdAt = DateTimeOffset.Now.ToString("O");

            // Original sample record 1: Whisky.
            InsertRecord(command, "SEED-001", "2026-12-11", "Bar",
                "Whisky", "Spirits", 24, 500m, createdAt);

            // Original sample record 2: Beer.
            InsertRecord(command, "SEED-002", "2026-12-11", "Bar",
                "Beer", "Beer", 36, 300m, createdAt);

            // Original sample record 3: Brandy.
            InsertRecord(command, "SEED-003", "2026-12-11", "Bar",
                "Brandy", "Spirits", 18, 400m, createdAt);

            // Original sample record 4: Vodka.
            InsertRecord(command, "SEED-004", "2026-12-11", "Bar",
                "Vodka", "Spirits", 12, 500m, createdAt);

            // Original sample record 5: Restaurant meals.
            InsertRecord(command, "SEED-005", "2026-12-11", "Restaurant",
                "Meals", "Food", 10, 350m, createdAt);

            // Original sample record 6: Previous-day beer.
            InsertRecord(command, "SEED-006", "2026-12-10", "Bar",
                "Beer", "Beer", 5, 300m, createdAt);

            // Commit all six records to the database.
            transaction.Commit();
        }

        // Inserts one sample record using the prepared SQL command.
        private static void InsertRecord(
            SqliteCommand command,
            string billId,
            string businessDate,
            string outlet,
            string item,
            string category,
            int quantity,
            decimal unitPrice,
            string createdAt)
        {
            // Assign values to the SQL parameters.
            command.Parameters["@BillId"].Value = billId;
            command.Parameters["@BusinessDate"].Value = businessDate;
            command.Parameters["@Outlet"].Value = outlet;
            command.Parameters["@Item"].Value = item;
            command.Parameters["@Category"].Value = category;
            command.Parameters["@Quantity"].Value = quantity;
            command.Parameters["@UnitPrice"].Value = (double)unitPrice;
            command.Parameters["@Amount"].Value = (double)(quantity * unitPrice);
            command.Parameters["@CreatedAt"].Value = createdAt;

            // Execute the insert operation.
            command.ExecuteNonQuery();
        }
    }
}
