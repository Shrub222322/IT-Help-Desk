using IT_Help_Desk.User_Files;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace IT_Help_Desk
{
    internal class DBAccess : Ilogger
    {
        private const string connnectionString = "Data Source=POS.db;Foreign Keys=True";
        public DBAccess()
        {
            InitializeDatabase();
        }

        public void showMessage(Employee employee)
        {
            MessageBox.Show("Welcome " + employee.GetUserType() + " " + employee.GetUsersRealName());
        }
        public void ResetDB()
        {
            try
            {
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"DROP TABLE IF EXISTS Login;";
                    command.ExecuteNonQuery();
                    command.CommandText = @"DROP TABLE IF EXISTS Users;";
                    command.ExecuteNonQuery();
                    command.CommandText = @"DROP TABLE IF EXISTS Tickets;";
                    command.ExecuteNonQuery();
                    command.CommandText = @"DROP TABLE IF EXISTS SessionTime;";
                    command.ExecuteNonQuery();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting database: {ex.Message}");
            }
        }
        public TimeSpan? TotalTicketElaspedTime(int ticketId)
        {
            try
            {
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT OpenedTime, TimeClosed FROM Tickets WHERE TicketId = @ticketId;";
                    command.Parameters.AddWithValue("@ticketId", ticketId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {                          
                            if (reader.IsDBNull(1))
                            {
                                return null;
                            }
                            DateTime openedTime = DateTime.Parse(reader.GetString(0));
                            DateTime timeClosed = DateTime.Parse(reader.GetString(1));     
                            return timeClosed - openedTime;
                        }

                    }
                }
                return null; // Return null if the ticketId is not found
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting session time into database: {ex.Message}");
                return null;
            }
        }

        public string GetTicketDetails(int ticketid)
        {
            try
            {
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();

                    command.CommandText = @"
            SELECT
                TicketId,
                OpenedTime,
                Description,
                TicketType,
                TicketStatus,
               TicketSeverity,
                TimeClosed
                FROM Tickets
                WHERE TicketId = $id;";

                    command.Parameters.AddWithValue("$id", ticketid);
                    string details = string.Empty;
                    using var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string timeclosed = reader["TimeClosed"].ToString()!;

                        if (reader["TimeClosed"] == DBNull.Value)
                        {
                            timeclosed = "Not Closed";
                        }


                        details = $"Ticket ID: {reader["TicketId"]}\n" +
                                  $"Opened Time: {reader["OpenedTime"]}\n" +
                                  $"Description: {reader["Description"]}\n" +
                                  $"Ticket Type: {reader["TicketType"]}\n" +
                                  $"Ticket Severity: {reader["TicketSeverity"]}\n" +
                                  $"Ticket Status: {reader["TicketStatus"]}\n" +
                                  $"Time Closed: {timeclosed}";
                    }
                    else
                    {
                        MessageBox.Show("No ticket found with the provided ID.");
                        
                    }
                    return details;

                }



            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error pulling ticket details from database: {ex.Message}");
                return string.Empty;
            }


        }
        public void DeleteUser(string username)
        {
            try
            {
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT Key FROM Login WHERE UserName = @username;";
                    command.Parameters.AddWithValue("@username", username);
                    var key = command.ExecuteScalar()?.ToString();
                    if (key == null)
                        return;
                    command.Parameters.Clear();

                    command.CommandText = @"DELETE FROM Users WHERE Key = @key;";
                    command.Parameters.AddWithValue("@key", key);
                    command.ExecuteNonQuery();
                    command.Parameters.Clear();

                    command.CommandText = @"DELETE FROM Login WHERE UserName = @username;";
                    command.Parameters.AddWithValue("@username", username);
                    command.ExecuteNonQuery();

                }



            }
            catch (Exception ex)
            {
                MessageBox.Show($"Please try again! {ex.Message}");
            }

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
                                           UserName String NOT NULL UNIQUE,
                                           Key TEXT NOT NULL UNIQUE,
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
                                           TicketSeverity TEXT NOT NULL,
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
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}");
            }
        }

        public string PullUsername(string name)
        {

            try
            {
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                   // command.CommandText = @"SELECT Name FROM Users WHERE Key = (SELECT Key FROM Login WHERE UserName = @username);";
                    command.CommandText = @"SELECT UserName FROM Login WHERE Key = (SELECT Key FROM Users WHERE Name = @name);";
                    command.Parameters.AddWithValue("@name", name);
                    //FOR THE LOVE OF GOD SAVE THE NAMES AS ADMIN, TECH OR EMPLOYEE.
                    var result = command.ExecuteScalar()?.ToString();
                    if (result != null)
                    {
                        return result;
                    }

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error pulling role from database: {ex.Message}");
            }
            return string.Empty;
        }


        public string PullName(string username)
        {

            try
            {
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT Name FROM Users WHERE Key = (SELECT Key FROM Login WHERE UserName = @username);";
                    command.Parameters.AddWithValue("@username", username);
                    //FOR THE LOVE OF GOD SAVE THE NAMES AS ADMIN, TECH OR EMPLOYEE.
                    var result = command.ExecuteScalar()?.ToString();
                    if (result != null)
                    {
                        return result;
                    }

                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error pulling role from database: {ex.Message}");
            }
            return string.Empty;
        }
        public string PullRole(string username)
        {
            try
            {
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"SELECT Role FROM Users WHERE Key = (SELECT Key FROM Login WHERE UserName = @username);";
                    command.Parameters.AddWithValue("@username", username);
                    //FOR THE LOVE OF GOD SAVE THE NAMES AS ADMIN, TECH OR EMPLOYEE.
                    var result = command.ExecuteScalar()?.ToString();
                    if (result != null)
                    {
                        return result;
                    }
 

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error pulling role from database: {ex.Message}");
            }
            return string.Empty;
        }

		public void AddTicket(string description,string ticketType, string severity)
		{
			using (var connection = new SqliteConnection(connnectionString))
			{
				connection.Open();

				var command = connection.CreateCommand();

				command.CommandText =
                @"
        INSERT INTO Tickets
        (
            OpenedTime,
            Description,
            TicketType,
            TicketSeverity,
            TicketStatus

        )
        VALUES
        (
            $time,
            $description,
            $type,
            $severity,
            'Open'
            
            
        )
        ";

				command.Parameters.AddWithValue("$time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
				command.Parameters.AddWithValue("$description", description);
				command.Parameters.AddWithValue("$type", ticketType);
                command.Parameters.AddWithValue("$severity", severity);

                command.ExecuteNonQuery();
			}
		}

        public List<Employee> AllUsers(List<Employee> Employee)
        {
            try
            {
                
                using (var connection = new SqliteConnection(connnectionString))
                {
                    connection.Open();

                    var sql = @"SELECT UserName FROM Login";
                    var command = new SqliteCommand(sql, connection);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var user = new Employee(reader.GetString(0))
                            {
                                //Key = reader.GetString(0),
                                //Username = reader.GetString(0),
                                
                            };
                            Employee.Add(user);
                        }
                    }



                    return Employee;

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"A error has occurred: {ex.Message}");
                return Employee;
            }

        }

        public void RemoveUser(string username)
        {


        }

        public void AddUser(string username, string key, string salt, string UserType, string Name)
        {

            using (var connection = new SqliteConnection(connnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();

                command.CommandText = @"SELECT * FROM Login WHERE UserName = @username OR Key = @key;";
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@key", key);
                if (command.ExecuteScalar() != null)
                {
                    return;
                }

            }

            using (var connection = new SqliteConnection(connnectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();

                command.CommandText =
                @"INSERT INTO Login (UserName, Key, Salt)
          VALUES (@username, @key, @salt);";

                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@key", key);
                command.Parameters.AddWithValue("@salt", salt);

                command.ExecuteNonQuery();

            }



            using (var connection = new SqliteConnection(connnectionString))

            {
                connection.Open();

                var command = connection.CreateCommand();

                command.CommandText = @"INSERT INTO Users (Key,Name,Role) VALUES (@key, @name, @role);";
                command.Parameters.AddWithValue("@key", key);
                command.Parameters.AddWithValue("@name", Name);
                command.Parameters.AddWithValue("@role", UserType);
                command.ExecuteNonQuery();
            }
        }

		public string? GetKey(string username)
		{
			using (var connection = new SqliteConnection(connnectionString))
			{
				connection.Open();

				var command = connection.CreateCommand();

				command.CommandText =
				@"SELECT Key
          FROM Login
          WHERE UserName = @username;";

				command.Parameters.AddWithValue("@username", username);

				return command.ExecuteScalar()?.ToString();
			}
		}

		public string? GetSalt(string username)
		{
			using (var connection = new SqliteConnection(connnectionString))
			{
				connection.Open();

				var command = connection.CreateCommand();

				command.CommandText =
				@"SELECT Salt
                FROM Login
                WHERE UserName = @username;";

				command.Parameters.AddWithValue("@username", username);

				return command.ExecuteScalar()?.ToString();
			}
		}

		public DataTable GetTicketsByStatus(string status)
		{
			DataTable tickets = new DataTable();

			using (var connection = new SqliteConnection(connnectionString))
			{
				connection.Open();

				var command = connection.CreateCommand();

				command.CommandText = @"
            SELECT
                TicketId,
                OpenedTime,
                Description,
                TicketType,
                TicketStatus,
               TicketSeverity,
                TimeClosed,
                TicketId || ' - ' || TicketType || ' - ' || TicketSeverity || ' - ' || OpenedTime || ' - ' || Description AS DisplayText
            FROM Tickets
            WHERE TicketStatus = $status COLLATE NOCASE
            ORDER BY OpenedTime DESC;
        ";

				command.Parameters.AddWithValue("$status", status);

				using (var reader = command.ExecuteReader())
				{
					tickets.Load(reader);
				}
			}

			return tickets;
		}

		public void UpdateTicketStatus(int ticketId, string newStatus)
		{
			using (var connection = new SqliteConnection(connnectionString))
			{
				connection.Open();

				var command = connection.CreateCommand();

				command.CommandText = @"
            UPDATE Tickets
            SET TicketStatus = $status,
                TimeClosed = CASE
                    WHEN $status = 'Closed' THEN $time
                    ELSE NULL
                END
            WHERE TicketId = $id;
        ";

				command.Parameters.AddWithValue("$status", newStatus);
				command.Parameters.AddWithValue("$time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
				command.Parameters.AddWithValue("$id", ticketId);

				command.ExecuteNonQuery();
			}
		}

        public void UpdateTicketSeverity(int ticketID, string NewPriority)
        {
            using (var connection = new SqliteConnection(connnectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();

                command.CommandText = @"
            UPDATE Tickets
            SET TicketSeverity = $severity
            WHERE TicketId = $id;
        ";

                command.Parameters.AddWithValue("$severity", NewPriority);
                command.Parameters.AddWithValue("$id", ticketID);

                command.ExecuteNonQuery();
            }


        }


		public void DeleteTicket(int ticketId)
		{
			using (var connection = new SqliteConnection(connnectionString))
			{
				connection.Open();

				var command = connection.CreateCommand();

				command.CommandText = @"
            DELETE FROM Tickets
            WHERE TicketId = $id;
        ";

				command.Parameters.AddWithValue("$id", ticketId);

				command.ExecuteNonQuery();
			}
		}
	}
}
