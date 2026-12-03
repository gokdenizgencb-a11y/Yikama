using System;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public class otohaliyikama
    {
       
        private static string baglantiCumlesi = "Server=localhost;Port=3307;Database=tirebolu_yikama;Uid=deniz;Pwd=deniz52!;";

        public static MySqlConnection BaglantiAl()
        {
            return new MySqlConnection(baglantiCumlesi);
        }

        public static string Sha256Sifrele(string sifre)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}