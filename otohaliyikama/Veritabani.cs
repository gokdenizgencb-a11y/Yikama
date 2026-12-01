using MySql.Data.MySqlClient;

namespace otohaliyikama
{
    public static class otohaliyikama
    {
        private static readonly string baglantiCumlesi = 
            "Server=localhost;Port=3307;Database=tirebolu_yikama;Uid=root;Pwd=;";

        public static MySqlConnection BaglantiAl()
        {
            return new MySqlConnection(baglantiCumlesi);
        }
    }
}