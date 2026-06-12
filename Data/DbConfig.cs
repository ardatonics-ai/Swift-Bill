using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace Swift_Bill.Data
{
    public static class DbConfig
    {
        public static string DbPath
        {
            get
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.CommonApplicationData
                    ),
                    "SwiftBill"
                );

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                return Path.Combine(folder, "SwiftBillSowmya.db");
            }
        }

        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection(
                $"Data Source={DbPath};Version=3;BusyTimeout=30000;"
            );

            conn.Open();

            using (var cmd = new SQLiteCommand(
                "PRAGMA foreign_keys = ON;",
                conn))
            {
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SQLiteCommand(
                "PRAGMA journal_mode=WAL;",
                conn))
            {
                cmd.ExecuteNonQuery();
            }

            return conn;
        }
    }
}