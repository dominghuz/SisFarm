using System.Globalization;
using System.Windows.Forms;

namespace View
{
    // Formatação de valores em Kwanza (AOA) num único sítio.
    // static: não guarda estado de nenhum objecto, por isso usa-se sem "new" (Moeda.Formatar(...)).
    // Se a moeda ou o formato mudarem, altera-se só esta classe.
    public static class Moeda
    {
        private static readonly CultureInfo CulturaAngola = CriarCulturaAngola();

        // Ex.: 1500m -> "1 500,00 Kz"
        public static string Formatar(decimal valor)
        {
            return valor.ToString("C", CulturaAngola);
        }

        // Faz uma coluna da grelha mostrar os valores em Kwanza.
        public static void FormatarColuna(DataGridViewColumn coluna)
        {
            coluna.DefaultCellStyle.Format = "C";
            coluna.DefaultCellStyle.FormatProvider = CulturaAngola;
            coluna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private static CultureInfo CriarCulturaAngola()
        {
            CultureInfo cultura;
            try
            {
                cultura = (CultureInfo)new CultureInfo("pt-AO").Clone();
            }
            catch (CultureNotFoundException)
            {
                // Windows antigo sem "pt-AO": usa português de Portugal e troca só a moeda.
                cultura = (CultureInfo)new CultureInfo("pt-PT").Clone();
            }

            cultura.NumberFormat.CurrencySymbol = "Kz";
            return cultura;
        }
    }
}
