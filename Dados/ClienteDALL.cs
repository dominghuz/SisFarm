//using System;
//using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace Dados
{
    public class ClienteDALL: ConnectionToSql
    {
        // Inserir Cliente
        public void InserirCliente(string nome, string telefone, string endereco)
        {
            string query = @"INSERT INTO Clientes (Nome, Telefone, Endereco) 
                             VALUES (@Nome, @Telefone, @Endereco)";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Telefone", telefone);
                cmd.Parameters.AddWithValue("@Endereco", endereco);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Listar Clientes
        public DataTable ListarClientes()
        {
            string query = "SELECT * FROM Clientes";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Atualizar Cliente
        public void AtualizarCliente(int clienteId, string nome, string telefone, string endereco)
        {
            string query = @"UPDATE Clientes 
                             SET Nome = @Nome, Telefone = @Telefone, Endereco = @Endereco 
                             WHERE ClienteID = @ClienteID";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@ClienteID", clienteId);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Telefone", telefone);
                cmd.Parameters.AddWithValue("@Endereco", endereco);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Buscar clientes por nome (pesquisa parcial)
        public DataTable BuscarClientePorNome(string nome)
        {
            string query = "SELECT * FROM Clientes WHERE Nome LIKE @Nome";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@Nome", $"%{nome}%");
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Verifica se o cliente tem vendas (se tiver, não pode ser apagado)
        public bool ClienteTemVendas(int clienteId)
        {
            string query = "SELECT COUNT(*) FROM Vendas WHERE ClienteID = @ClienteID";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@ClienteID", clienteId);

                connection.Open();
                return System.Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Deletar Cliente
        public void DeletarCliente(int clienteId)
        {
            string query = "DELETE FROM Clientes WHERE ClienteID = @ClienteID";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@ClienteID", clienteId);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
