namespace Utils
{
    public class ConnectionDB
    {
        private static readonly string _connectionString =
            "Data Source=localhost;Initial Catalog=LocadoraBD;User ID=Sa;Password=SqlServer2025;TrustServerCertificate=True";

        public static string GetConnectionString()

        {

            return _connectionString;

        }

    }
}
