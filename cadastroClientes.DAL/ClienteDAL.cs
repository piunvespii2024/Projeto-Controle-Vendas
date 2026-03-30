using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Configuration;
using CadastroClientes.Model;

namespace CadastroClientes.DAL
{
using System;
using System.Configuration;

    public class ClienteDAL
    {
        // Lê a connection string do arquivo de configuração (App.config). Se não estiver definida,
        // tenta usar a variável de ambiente 'CADASTRODB_CONNECTION'. Como último recurso, usa
        // uma connection string padrão com placeholder; substitua 'YOUR_PASSWORD_HERE'.
        private string connectionString = ConfigurationManager.ConnectionStrings["CadastroDB"]?.ConnectionString
            ?? Environment.GetEnvironmentVariable("CADASTRODB_CONNECTION")
            ?? "Server=localhost;Database=cadastrodb;Uid=appuser;Pwd=YOUR_PASSWORD_HERE;";

        public void Salvar(Cliente cliente)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Clientes (Nome, Email, Telefone, Endereco) VALUES (@Nome, @Email, @Telefone, @Endereco)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
                cmd.Parameters.AddWithValue("@Email", cliente.Email);
                cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                cmd.Parameters.AddWithValue("@Endereco", cliente.Endereco);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Cliente> Listar()
        {
            var lista = new List<Cliente>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Clientes";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Cliente
                    {
                        Id = reader.GetInt32("Id"),
                        Nome = reader.GetString("Nome"),
                        Email = reader.GetString("Email"),
                        Telefone = reader.GetString("Telefone"),
                        Endereco = reader.GetString("Endereco")
                    });
                }
            }
            return lista;
        }

        public void Atualizar(Cliente cliente)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE Clientes SET Nome=@Nome, Email=@Email, Telefone=@Telefone, Endereco=@Endereco WHERE Id=@Id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
                cmd.Parameters.AddWithValue("@Email", cliente.Email);
                cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                cmd.Parameters.AddWithValue("@Endereco", cliente.Endereco);
                cmd.Parameters.AddWithValue("@Id", cliente.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Clientes WHERE Id=@Id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}