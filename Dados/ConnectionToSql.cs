using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//using System.Data.SqlClient;

using System.Data.SQLite;


namespace Dados
{
    // abstract: esta classe não pode ser instanciada directamente (new ConnectionToSql() dá erro).
    // Só existe para ser herdada pelos DALs, que usam o GetConnection().
    public abstract class ConnectionToSql
    {
        private readonly string ConnectionString;

        // protected: numa classe abstracta, só as classes filhas chamam o construtor.
        protected ConnectionToSql()
        {
            // A BD fica ao lado do .exe (View\bin\Debug\sisfarm.db) e é criada se não existir.
            // Foreign Keys=True: no SQLite as chaves estrangeiras vêm desligadas por defeito.
            string caminho = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sisfarm.db");
            ConnectionString = $"Data Source={caminho};Version=3;Foreign Keys=True;";
        }

        protected SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }

        // Executa um SELECT com parâmetros e devolve o resultado numa DataTable.
        // Está na classe base porque é útil a todos os DALs (herança: escreve-se uma vez, usa-se em todos).
        // "params" permite passar quantos parâmetros forem precisos: Consultar(sql, ("@A", 1), ("@B", 2)).
        protected System.Data.DataTable Consultar(string query, params (string Nome, object Valor)[] parametros)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                foreach (var p in parametros)
                    cmd.Parameters.AddWithValue(p.Nome, p.Valor);

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                System.Data.DataTable table = new System.Data.DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
