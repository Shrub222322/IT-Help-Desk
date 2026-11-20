using System;

public class db
{
	public dbacess()
	{
	}

    public void InitializeDatabase()
    {
        try
        {
            using (var connection = new SqliteConnection(connnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @" CREATE TABLE IF NOT EXISTS Login (
                                           UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                                           UserName String NOT NULL,
                                           Key TEXT NOT NULL
                                           Salt TEXT NOT NULL);";
                command.ExecuteNonQuery();
                command.CommandText = @" CREATE TABLE IF NOT EXISTS Users (
                                           Key TEXT PRIMARY KEY,
                                           Name TEXT NOT NULL,
                                           Role TEXT NOT NULL,
                                           FOREIGN KEY (Key) REFERENCES Login(Key));";
                command.ExecuteNonQuery();
                command.CommandText = @" CREATE TABLE IF NOT EXISTS Tickets (
                                           TicketId INTEGER PRIMARY KEY AUTOINCREMENT,
                                           OpenedTime DATE NOT NULL,
                                           Description TEXT NOT NULL,
                                           TicketType TEXT NOT NULL,
                                           TicketStatus TEXT NOT NULL,
                                           TimeClosed DATE);";
                command.ExecuteNonQuery();
                command.CommandText = @" CREATE TABLE IF NOT EXISTS SessionTime (
                                           SessionID INTEGER PRIMARY KEY AUTOINCREMENT,
                                           Name TEXT NOT NULL,
                                           LoginTime DATE NOT NULL,
                                           LogoutTime DATE,
                                           ElasedTime DATE);";
                command.ExecuteNonQuery();

            }
        }
}
