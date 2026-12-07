// Creates MySQL connections from the "pmsDB" connection string in App.config.

using MySql.Data.MySqlClient;
using System.Configuration;

namespace PMS_v1.Database
{
    public static class Db
    {
        // Returns a new, unopened connection; the caller opens and disposes it.
        public static MySqlConnection GetConnection() =>
        new MySqlConnection(ConfigurationManager.ConnectionStrings["pmsDB"].ConnectionString);

    }
}