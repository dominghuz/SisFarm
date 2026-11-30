using System;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Dados
{
    // Cria a base de dados SisFarm, as tabelas e os dados de exemplo no SQL Server.
    // É chamado uma vez no arranque da aplicação (ver View\Program.cs).
    public class InicializadorBaseDados
    {
        // O schema.sql vai "embutido" dentro do Dados.dll (Build Action = Embedded Resource),
        // por isso não é preciso copiar o ficheiro .sql para a pasta bin.
        private const string NomeRecursoSchema = "Dados.BaseDados.schema.sql";

        public void Garantir()
        {
            string script = LerScript();

            // A base de dados SisFarm pode ainda não existir, por isso liga-se à "master"
            // (que existe sempre); o próprio script faz CREATE DATABASE e USE SisFarm.
            var builder = new SqlConnectionStringBuilder(ConnectionToSql.LerConnectionString());
            builder.InitialCatalog = "master";

            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();

                // O SQL Server não percebe "GO": corta-se o script em blocos e envia-se um a um.
                // (Sem transacção: CREATE DATABASE não pode correr dentro de uma.
                //  Não faz mal, porque o script só cria o que ainda não existe.)
                foreach (string bloco in DividirEmBlocos(script))
                {
                    using (SqlCommand cmd = new SqlCommand(bloco, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // Divide nas linhas que só têm "GO" (maiúsculas ou minúsculas, com espaços à volta).
        private static string[] DividirEmBlocos(string script)
        {
            string[] partes = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            return Array.FindAll(partes, p => !string.IsNullOrWhiteSpace(SemComentarios(p)));
        }

        private static string SemComentarios(string bloco)
        {
            return Regex.Replace(bloco, @"--.*$", "", RegexOptions.Multiline);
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
