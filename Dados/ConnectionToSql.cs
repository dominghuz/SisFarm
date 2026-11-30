using System;
using System.Configuration;
using System.Data.SqlClient;


namespace Dados
{
    // abstract: esta classe não pode ser instanciada directamente (new ConnectionToSql() dá erro).
    // Só existe para ser herdada pelos DALs, que usam o GetConnection().
    public abstract class ConnectionToSql
    {
        // Nome da connection string no View\App.config (<connectionStrings>).
        // Para mudar de servidor (ex.: outro portátil), edita-se só o App.config — não é preciso recompilar.
        private const string NomeConnectionString = "SisFarm";

        private readonly string ConnectionString;

        // protected: numa classe abstracta, só as classes filhas chamam o construtor.
        protected ConnectionToSql()
        {
            ConnectionString = LerConnectionString();
        }

        internal static string LerConnectionString()
        {
            ConnectionStringSettings config = ConfigurationManager.ConnectionStrings[NomeConnectionString];
            if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString))
                throw new InvalidOperationException(
                    $"Falta a connection string \"{NomeConnectionString}\" no App.config.");

            return config.ConnectionString;
        }

        protected SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Executa um SELECT com parâmetros e devolve o resultado numa DataTable.
        // Está na classe base porque é útil a todos os DALs (herança: escreve-se uma vez, usa-se em todos).
        // "params" permite passar quantos parâmetros forem precisos: Consultar(sql, ("@A", 1), ("@B", 2)).
        protected System.Data.DataTable Consultar(string query, params (string Nome, object Valor)[] parametros)
        {
            using (SqlConnection connection = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                foreach (var p in parametros)
                    cmd.Parameters.AddWithValue(p.Nome, p.Valor ?? DBNull.Value);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                System.Data.DataTable table = new System.Data.DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
