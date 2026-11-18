using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dados
{
    public class FornecedorDAL: ConnectionToSql
    {
        // Método para inserir um fornecedor
        public void InserirFornecedor(string nome, string telefone, string endereco, string nif)
        {
            string query = @"INSERT INTO Fornecedores (Nome, Telefone, Endereco, NIF)
                             VALUES (@Nome, @Telefone, @Endereco, @NIF)";

            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Telefone", telefone);
                cmd.Parameters.AddWithValue("@Endereco", endereco);
                cmd.Parameters.AddWithValue("@NIF", nif);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Método para listar todos os fornecedores
        public DataTable ListarFornecedores()
        {
            string query = "SELECT * FROM Fornecedores";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Método para atualizar um fornecedor existente
        public void AtualizarFornecedor(int fornecedorId, string nome, string telefone, string endereco, string nif)
        {
            string query = @"UPDATE Fornecedores
                             SET Nome = @Nome, Telefone = @Telefone, Endereco = @Endereco, NIF = @NIF
                             WHERE FornecedorID = @FornecedorID";

            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@FornecedorID", fornecedorId);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Telefone", telefone);
                cmd.Parameters.AddWithValue("@Endereco", endereco);
                cmd.Parameters.AddWithValue("@NIF", nif);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Método para deletar um fornecedor
        public void DeletarFornecedor(int fornecedorId)
        {
            string query = "DELETE FROM Fornecedores WHERE FornecedorID = @FornecedorID";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@FornecedorID", fornecedorId);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Verifica se o fornecedor tem produtos (se tiver, não pode ser apagado)
        public bool FornecedorTemProdutos(int fornecedorId)
        {
            string query = "SELECT COUNT(*) FROM Produtos WHERE FornecedorID = @FornecedorID";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@FornecedorID", fornecedorId);

                connection.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Método para buscar fornecedor por nome
        public DataTable BuscarFornecedorPorNome(string nome)
        {
            string query = "SELECT * FROM Fornecedores WHERE Nome LIKE @Nome";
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

        // Método para buscar fornecedores por nome OU NIF (pesquisa parcial)
        public DataTable BuscarFornecedores(string termo)
        {
            string query = "SELECT * FROM Fornecedores WHERE Nome LIKE @Termo OR NIF LIKE @Termo";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@Termo", $"%{termo}%");
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Método para buscar fornecedor por NIF
        public DataTable BuscarFornecedorPorNIF(string nif)
        {
            string query = "SELECT * FROM Fornecedores WHERE NIF = @NIF";
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@NIF", nif);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
