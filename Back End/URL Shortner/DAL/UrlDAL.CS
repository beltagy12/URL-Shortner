using Microsoft.Data.SqlClient;
using System;

namespace DVLD_DataAccess.DAL
{
    public class UrlDAL
    {
        private string connString = clsDataAccessSettings.ConnectionString;

        public void InsertUrl(string longUrl, string shortCode)
        {
            using var conn = new SqlConnection(connString);
            string sql = "INSERT INTO URLs(LongURL, ShortCode) VALUES(@LongURL, @ShortCode)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@LongURL", longUrl);
            cmd.Parameters.AddWithValue("@ShortCode", shortCode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public string GetShortCodeByLongUrl(string longUrl)
        {
            using var conn = new SqlConnection(connString);
            string sql = "SELECT ShortCode FROM URLs WHERE LongURL = @LongURL";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@LongURL", longUrl);
            conn.Open();
            var result = cmd.ExecuteScalar();
            return result == null ? null : result.ToString();
        }

        public string GetLongUrl(string shortCode)
        {
            using var conn = new SqlConnection(connString);
            string sql = "SELECT LongURL FROM URLs WHERE ShortCode = @ShortCode";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ShortCode", shortCode);
            conn.Open();
            var result = cmd.ExecuteScalar();
            return result == null ? null : result.ToString();
        }

        public bool ShortCodeExists(string shortCode)
        {
            using var conn = new SqlConnection(connString);
            string sql = "SELECT COUNT(1) FROM URLs WHERE ShortCode = @ShortCode";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ShortCode", shortCode);
            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

     
        public void IncrementClicks(string shortCode)
        {
            using var conn = new SqlConnection(connString);
            string sql = "UPDATE URLs SET Clicks = Clicks + 1 WHERE ShortCode = @ShortCode";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ShortCode", shortCode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}