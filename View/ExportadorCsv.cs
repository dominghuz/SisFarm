using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace View
{
    // Exporta o conteúdo de uma grelha para um ficheiro CSV que abre directamente no Excel.
    public static class ExportadorCsv
    {
        // ';' como separador e vírgula decimal: é o que o Excel em português espera.
        private const string Separador = ";";
        private static readonly CultureInfo CulturaPt = new CultureInfo("pt-PT");

        public static void Exportar(DataGridView grelha, string caminho)
        {
            StringBuilder csv = new StringBuilder();

            // Cabeçalho: só as colunas visíveis
            foreach (DataGridViewColumn coluna in grelha.Columns)
                if (coluna.Visible)
                    csv.Append(Escapar(coluna.HeaderText)).Append(Separador);
            csv.AppendLine();

            // Linhas
            foreach (DataGridViewRow linha in grelha.Rows)
            {
                foreach (DataGridViewColumn coluna in grelha.Columns)
                    if (coluna.Visible)
                        csv.Append(Escapar(FormatarValor(linha.Cells[coluna.Index].Value))).Append(Separador);
                csv.AppendLine();
            }

            // UTF-8 com BOM para o Excel mostrar bem os acentos (ç, ã, é...)
            File.WriteAllText(caminho, csv.ToString(), new UTF8Encoding(true));
        }

        private static string FormatarValor(object valor)
        {
            switch (valor)
            {
                case null:
                case DBNull _:
                    return "";
                case decimal d:
                    return d.ToString("0.00", CulturaPt);
                case double db:
                    return db.ToString("0.00", CulturaPt);
                case DateTime dt:
                    return dt.ToString("dd/MM/yyyy HH:mm");
                default:
                    return valor.ToString();
            }
        }

        // Se o texto tiver ';', aspas ou quebras de linha, vai entre aspas (regra do formato CSV).
        private static string Escapar(string texto)
        {
            if (texto.Contains(Separador) || texto.Contains("\"") || texto.Contains("\n"))
                return "\"" + texto.Replace("\"", "\"\"") + "\"";
            return texto;
        }
    }
}
