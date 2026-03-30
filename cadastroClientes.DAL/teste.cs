using MySql.Data.MySqlClient;
using System.Configuration;

public class TesteConexao
{
    public void Conectar()
    {
        string connStr = ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString;
        using (var conn = new MySqlConnection(connStr))
        {
            conn.Open();
            Console.WriteLine("Conexão bem-sucedida!");
        }
    }
}