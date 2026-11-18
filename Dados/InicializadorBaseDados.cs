using System;
using System.Data.SQLite;
using System.IO;
using System.Reflection;

namespace Dados
{
    // Cria as tabelas e os dados de exemplo no ficheiro sisfarm.db.
    // É chamado uma vez no arranque da aplicação (ver View\Program.cs).
    public class InicializadorBaseDados : ConnectionToSql
    {
        // O schema.sql vai "embutido" dentro do Dados.dll (Build Action = Embedded Resource),
        // por isso não é preciso copiar o ficheiro .sql para a pasta bin.
        private const string NomeRecursoSchema = "Dados.BaseDados.schema.sql";

        public void Garantir()
        {
            string script = LerScript();

            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                // Transacção: ou corre o script todo, ou não fica nada a meio.
                using (SQLiteTransaction transacao = connection.BeginTransaction())
                using (SQLiteCommand cmd = new SQLiteCommand(script, connection, transacao))
                {
                    cmd.ExecuteNonQuery();
                    transacao.Commit();
                }
            }
        }

        private static string LerScript()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            using (Stream stream = assembly.GetManifestResourceStream(NomeRecursoSchema))
            {
                if (stream == null)
                    throw new InvalidOperationException($"Recurso '{NomeRecursoSchema}' não encontrado no Dados.dll.");

                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
