using Microsoft.Data.Sqlite;

using var connection = new SqliteConnection("Data Source=app.db");
connection.Open();

using var command = connection.CreateCommand();
command.CommandText = """
        CREATE TABLE IF NOT EXISTS Todos (
        Id INTEGER PRIMARY KEY AUTOINCREMENT, 
        Title TEXT NOT NULL);
    """;
command.ExecuteNonQuery();
