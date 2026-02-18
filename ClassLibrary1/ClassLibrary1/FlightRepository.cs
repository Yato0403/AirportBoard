using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.IO;

namespace AirportBoard.Library
{
    // Репозиторий для работы с базой данных SQLite через Microsoft.Data.Sqlite.
    public class FlightRepository
    {
        private string _connectionString;

        public FlightRepository(string dbPath)
        {
            // Упрощенная строка подключения для Microsoft.Data.Sqlite
            _connectionString = $"Data Source={dbPath};";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                string createAirlines = @"CREATE TABLE IF NOT EXISTS Airlines (
                                            Code TEXT PRIMARY KEY,
                                            Name TEXT NOT NULL
                                          );";
                
                string createFlights = @"CREATE TABLE IF NOT EXISTS Flights (
                                            FlightNumber TEXT PRIMARY KEY,
                                            ScheduleTime TEXT NOT NULL,
                                            Status TEXT NOT NULL,
                                            AirlineCode TEXT NOT NULL,
                                            Type TEXT NOT NULL,
                                            Origin TEXT,
                                            Destination TEXT,
                                            Gate TEXT,
                                            FOREIGN KEY(AirlineCode) REFERENCES Airlines(Code)
                                          );";

                using (var command = new SqliteCommand(createAirlines, connection))
                    command.ExecuteNonQuery();

                using (var command = new SqliteCommand(createFlights, connection))
                    command.ExecuteNonQuery();

                string seedAirline = "INSERT OR IGNORE INTO Airlines (Code, Name) VALUES ('SU', 'Aeroflot'), ('S7', 'S7 Airlines');";
                using (var command = new SqliteCommand(seedAirline, connection))
                    command.ExecuteNonQuery();
            }
        }

        public void SaveFlight(Flight flight)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                string sql = @"INSERT OR REPLACE INTO Flights 
                               (FlightNumber, ScheduleTime, Status, AirlineCode, Type, Origin, Destination, Gate) 
                               VALUES (@fn, @st, @stat, @ac, @type, @orig, @dest, @gate)";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@fn", flight.FlightNumber);
                    command.Parameters.AddWithValue("@st", flight.ScheduleTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@stat", flight.Status);
                    command.Parameters.AddWithValue("@ac", flight.Airline.Code);

                    if (flight is ArrivalFlight arrival)
                    {
                        command.Parameters.AddWithValue("@type", "Arrival");
                        command.Parameters.AddWithValue("@orig", arrival.Origin ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@dest", DBNull.Value);
                        command.Parameters.AddWithValue("@gate", DBNull.Value);
                    }
                    else if (flight is DepartureFlight departure)
                    {
                        command.Parameters.AddWithValue("@type", "Departure");
                        command.Parameters.AddWithValue("@orig", DBNull.Value);
                        command.Parameters.AddWithValue("@dest", departure.Destination ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@gate", departure.Gate ?? (object)DBNull.Value);
                    }

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Flight> LoadAllFlights()
        {
            var flights = new List<Flight>();
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                string sql = @"SELECT f.*, a.Name as AirlineName 
                               FROM Flights f 
                               JOIN Airlines a ON f.AirlineCode = a.Code";

                using (var command = new SqliteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string type = reader["Type"].ToString();
                        var airline = new Airline(reader["AirlineName"].ToString(), reader["AirlineCode"].ToString());
                        string flightNumber = reader["FlightNumber"].ToString();
                        DateTime time = DateTime.Parse(reader["ScheduleTime"].ToString());
                        string status = reader["Status"].ToString();

                        Flight flight;
                        if (type == "Arrival")
                        {
                            flight = new ArrivalFlight(flightNumber, time, airline, reader["Origin"].ToString());
                        }
                        else
                        {
                            flight = new DepartureFlight(flightNumber, time, airline, 
                                reader["Destination"].ToString(), reader["Gate"].ToString());
                        }
                        flight.Status = status;
                        flights.Add(flight);
                    }
                }
            }
            return flights;
        }

        public void DeleteFlight(string flightNumber)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SqliteCommand("DELETE FROM Flights WHERE FlightNumber = @fn", connection))
                {
                    command.Parameters.AddWithValue("@fn", flightNumber);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
