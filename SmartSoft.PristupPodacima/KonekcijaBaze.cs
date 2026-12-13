using Microsoft.Data.SqlClient;

namespace SmartSoft.PristupPodacima
{
    public static class KonekcijaBaze
    {
        private const string konekcioniString =
            @"Server=.\SQLEXPRESS;Database=SmartSoftBaza;" +
            "Integrated Security=True;Encrypt=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection KreirajKonekciju()
        {
            return new SqlConnection(konekcioniString);
        }

        public static void ProveriKonekciju()
        {
            using (SqlConnection konekcija = KreirajKonekciju())
            {
                konekcija.Open();
            }
        }
    }
}
