using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Security.Cryptography;
namespace CodeBreaker
{
    public static class Database
    {
        private static string HashPassword(string password, byte[] salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );

            return Convert.ToBase64String(hash);
        }
        private static readonly string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "CodeBreaker");

        private static readonly string dbPath =
            Path.Combine(folder, "codebreaker.db");

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = dbPath,
                    ForeignKeys = true
                }.ToString());
        }

        public static void Initialize()
        {
            Directory.CreateDirectory(folder);

            using var connection = GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    PasswordSalt TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Scores (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Level TEXT NOT NULL,
                    Score INTEGER NOT NULL,
                    PlayedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                );
            ";

            command.ExecuteNonQuery();
        }
        public static bool RegisterUser(string username, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            string passwordHash = HashPassword(password, salt);

            using var connection = GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
        INSERT INTO Users (Username, PasswordHash, PasswordSalt)
        VALUES (@username, @hash, @salt)
        ON CONFLICT(Username) DO NOTHING;
    ";

            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@hash", passwordHash);
            command.Parameters.AddWithValue("@salt", Convert.ToBase64String(salt));

            return command.ExecuteNonQuery() > 0;
        }
        public static int? LoginUser(string username, string password)
        {
            using var connection = GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
        SELECT Id, PasswordHash, PasswordSalt
        FROM Users
        WHERE Username = @username;
    ";

            command.Parameters.AddWithValue("@username", username);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            int userId = reader.GetInt32(0);
            string storedHash = reader.GetString(1);
            string storedSalt = reader.GetString(2);

            byte[] salt = Convert.FromBase64String(storedSalt);
            string enteredHash = HashPassword(password, salt);

            if (CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(enteredHash),
                Convert.FromBase64String(storedHash)))
            {
                return userId;
            }

            return null;
        }
        public static void SaveScore(int userId, string level, int score)
        {
            using var connection = GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
        INSERT INTO Scores (UserId, Level, Score)
        VALUES (@userId, @level, @score);
    ";

            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@level", level);
            command.Parameters.AddWithValue("@score", score);

            command.ExecuteNonQuery();
        }
        public static List<int> GetScores(int userId)
        {
            List<int> scores = new List<int>();

            using var connection = GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
        SELECT Score FROM Scores
        WHERE UserId = @userId
        ORDER BY Id ASC;
    ";

            command.Parameters.AddWithValue("@userId", userId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                scores.Add(reader.GetInt32(0));
            }

            return scores;
        }
    }
}