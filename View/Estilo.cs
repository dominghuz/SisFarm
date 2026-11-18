using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace View
{
    // Cores e estilos da aplicação num só sítio, para todos os ecrãs ficarem iguais.
    public static class Estilo
    {
        public static readonly Color Verde = Color.FromArgb(23, 156, 138);
        public static readonly Color VerdeClaro = Color.FromArgb(174, 235, 227);
        public static readonly Color FundoPainel = Color.FromArgb(240, 252, 250);
        public static readonly Color Vermelho = Color.FromArgb(232, 0, 0);
        public static readonly Color Laranja = Color.FromArgb(230, 126, 34);
        public static readonly Color Azul = Color.FromArgb(41, 128, 185);
        public static readonly Color TextoEscuro = Color.FromArgb(71, 69, 94);

        // Aplica o estilo padrão (o mesmo do ecrã de Produtos) a uma grelha só de leitura.
        public static void AplicarGrelha(Guna2DataGridView grelha)
        {
            grelha.ReadOnly = true;
            grelha.AllowUserToAddRows = false;
            grelha.AllowUserToDeleteRows = false;
            grelha.AllowUserToResizeRows = false;
            grelha.MultiSelect = false;
            grelha.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grelha.RowHeadersVisible = false;
            grelha.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grelha.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grelha.ColumnHeadersHeight = 32;

            grelha.ThemeStyle.BackColor = Color.White;
            grelha.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            grelha.ThemeStyle.HeaderStyle.BackColor = Verde;
            grelha.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            grelha.ThemeStyle.HeaderStyle.Font = new Font("Poppins", 9F, FontStyle.Bold);
            grelha.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            grelha.ThemeStyle.HeaderStyle.Height = 32;
            grelha.ThemeStyle.RowsStyle.BackColor = Color.White;
            grelha.ThemeStyle.RowsStyle.Font = new Font("Poppins", 8F);
            grelha.ThemeStyle.RowsStyle.ForeColor = TextoEscuro;
            grelha.ThemeStyle.RowsStyle.SelectionBackColor = VerdeClaro;
            grelha.ThemeStyle.RowsStyle.SelectionForeColor = TextoEscuro;
            grelha.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grelha.ThemeStyle.RowsStyle.Height = 26;
            grelha.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            grelha.ThemeStyle.ReadOnly = true;
        }

        // Formata como moeda (Kz) as colunas da grelha que existirem com estes nomes.
        public static void FormatarColunasMoeda(DataGridView grelha, params string[] colunas)
        {
            foreach (string nome in colunas)
                if (grelha.Columns.Contains(nome))
                    Moeda.FormatarColuna(grelha.Columns[nome]);
        }
    }
}
