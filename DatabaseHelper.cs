using System;
using System.Data.SQLite;

namespace OgrenciNotSistemi
{
    public class DatabaseHelper
    {
        private static string connectionString = "Data Source=ogrenci.db;Version=3;";

        public static void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                string createTables = @"
                    CREATE TABLE IF NOT EXISTS Ogrenciler (
                        OgrenciID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Ad TEXT NOT NULL,
                        Soyad TEXT NOT NULL,
                        OgrenciNo TEXT NOT NULL,
                        Bolum TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Dersler (
                        DersID INTEGER PRIMARY KEY AUTOINCREMENT,
                        DersAdi TEXT NOT NULL,
                        DersKodu TEXT NOT NULL,
                        Kredi INTEGER
                    );

                    CREATE TABLE IF NOT EXISTS Notlar (
                        NotID INTEGER PRIMARY KEY AUTOINCREMENT,
                        OgrenciID INTEGER,
                        DersID INTEGER,
                        Vize REAL,
                        Final REAL,
                        FOREIGN KEY(OgrenciID) REFERENCES Ogrenciler(OgrenciID),
                        FOREIGN KEY(DersID) REFERENCES Dersler(DersID)
                    );
                ";

                using (var command = new SQLiteCommand(createTables, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}