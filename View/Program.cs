using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Cria a base de dados SisFarm no SQL Server (tabelas + dados de exemplo) se ainda não existir.
            // O servidor está configurado no App.config (connectionStrings -> "SisFarm").
            try
            {
                new Dados.InicializadorBaseDados().Garantir();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível preparar a base de dados:\n{ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new formMain());
        }
    }
}
