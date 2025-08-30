namespace Aplicacao2
{
    public static class DatabaseConfig
    {
        public static bool UseMongoDB { get; set; } = false;

        public static string MongoConnectionString { get; set; } = "mongodb://lizcontrol:lizcontrol@54.161.220.63:27017/?authSource=lizcontrol";
        public static string PostgresConnectionString { get; set; } = "Host=bd2025-1.cribqpnvy3s8.us-east-1.rds.amazonaws.com;Username=professor;Password=professor;Database=projlogico";
    }
}
