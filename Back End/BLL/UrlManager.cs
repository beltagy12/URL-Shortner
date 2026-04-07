using DVLD_DataAccess.DAL;
using System;
using System.Text;

namespace DVLD_DataAccess.BLL
{
    public class UrlManager
    {
        private UrlDAL urlDAL = new UrlDAL();
        private static readonly string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private Random random = new Random();

        private string GenerateShortCode(int length = 6)
        {
            string code;
            do
            {
                var sb = new StringBuilder();
                for (int i = 0; i < length; i++)
                    sb.Append(chars[random.Next(chars.Length)]);
                code = sb.ToString();
            } while (urlDAL.ShortCodeExists(code));
            return code;
        }

        public string CreateOrGetShortUrl(string longUrl)
        {
            string existingCode = urlDAL.GetShortCodeByLongUrl(longUrl);
            if (!string.IsNullOrEmpty(existingCode))
                return existingCode;

            string code = GenerateShortCode();
            urlDAL.InsertUrl(longUrl, code);
            return code;
        }

        public string GetLongUrl(string shortCode)
        {
            return urlDAL.GetLongUrl(shortCode);
        }

       
        public void RecordClick(string shortCode)
        {
            urlDAL.IncrementClicks(shortCode);
        }
    }
}