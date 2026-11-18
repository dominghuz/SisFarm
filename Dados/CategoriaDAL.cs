using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dados
{
    public class CategoriaDAL: ConnectionToSql
    {

        public void InserirCategoria(string nome)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                string query = "INSERT INTO Categorias (Nome) VALUES (@Nome)";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nome", nome);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Categoria> ListarCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();

            using (SQLiteConnection conn = GetConnection())
            {
                string query = "SELECT CategoriaID, Nome FROM Categorias";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);

                conn.Open();
                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    categorias.Add(new Categoria
                    {
                        CategoriaID = Convert.ToInt32(reader.GetValue(0)),
                        Nome = reader.GetString(1)
                    });
                }
            }

            return categorias;
        }

        public void AtualizarCategoria(int categoriaID, string nome)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                string query = "UPDATE Categorias SET Nome = @Nome WHERE CategoriaID = @CategoriaID";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoriaID", categoriaID);
                cmd.Parameters.AddWithValue("@Nome", nome);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Verifica se a categoria tem produtos (se tiver, não pode ser apagada)
        public bool CategoriaTemProdutos(int categoriaID)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Produtos WHERE CategoriaID = @CategoriaID";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoriaID", categoriaID);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void DeletarCategoria(int categoriaID)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                string query = "DELETE FROM Categorias WHERE CategoriaID = @CategoriaID";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoriaID", categoriaID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Classe Categoria (representa a tabela Categorias no banco de dados)
    public class Categoria
    {
        public int CategoriaID { get; set; }
        public string Nome { get; set; }
    }
}
