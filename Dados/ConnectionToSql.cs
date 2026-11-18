using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//using System.Data.SqlClient;

using System;
using System.Data.SQLite;


namespace Dados
{
    public abstract class ConnectionToSql
    {
        private readonly string ConnectionString;

        public ConnectionToSql()
        {
            string caminho = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sisfarm.db");
            ConnectionString = $"Data Source={caminho};Version=3;Foreign Keys=True;";
        }

        protected SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }
    }
}
