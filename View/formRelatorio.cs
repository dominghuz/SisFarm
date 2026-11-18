using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Negocio;

namespace View
{
    public partial class formRelatorio : Form
    {
        private RelatorioBLL relatorioBLL = new RelatorioBLL();
        private VendaBLL vendaBLL = new VendaBLL();

        public formRelatorio()
        {
            InitializeComponent();
            Estilo.AplicarGrelha(dgvRelatorio);
        }

        private void formRelatorio_Load(object sender, EventArgs e)
        {
            // Cada opção liga o texto mostrado ao valor do enum TipoRelatorio.
            cbTipo.DisplayMember = "Nome";
            cbTipo.ValueMember = "Tipo";
            cbTipo.DataSource = new[]
            {
                new { Tipo = TipoRelatorio.VendasPorPeriodo,     Nome = "Vendas por período" },
                new { Tipo = TipoRelatorio.ProdutosMaisVendidos, Nome = "Produtos mais vendidos" },
                new { Tipo = TipoRelatorio.VendasPorCliente,     Nome = "Vendas por cliente" },
                new { Tipo = TipoRelatorio.VendasPorCategoria,   Nome = "Vendas por categoria" },
                new { Tipo = TipoRelatorio.Inventario,           Nome = "Inventário (stock actual)" }
            };

            // Período por defeito: do início do mês até hoje
            dtpDe.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpAte.Value = DateTime.Today;

            GerarRelatorio();
        }

        private TipoRelatorio TipoSelecionado => (TipoRelatorio)cbTipo.SelectedValue;

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cbTipo.SelectedValue is TipoRelatorio)) return; // ainda a carregar

            // O inventário não usa datas
            bool usaPeriodo = relatorioBLL.UsaPeriodo(TipoSelecionado);
            dtpDe.Enabled = usaPeriodo;
            dtpAte.Enabled = usaPeriodo;

            GerarRelatorio();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            GerarRelatorio();
        }

        private void GerarRelatorio()
        {
            if (!(cbTipo.SelectedValue is TipoRelatorio)) return;

            try
            {
                DataTable relatorio = relatorioBLL.Gerar(TipoSelecionado, dtpDe.Value, dtpAte.Value);
                dgvRelatorio.DataSource = relatorio;

                // Formatação das colunas
                Estilo.FormatarColunasMoeda(dgvRelatorio, "Total", "Preco");
                if (dgvRelatorio.Columns.Contains("Preco")) dgvRelatorio.Columns["Preco"].HeaderText = "Preço";
                if (dgvRelatorio.Columns.Contains("Data")) dgvRelatorio.Columns["Data"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                if (dgvRelatorio.Columns.Contains("Nº")) dgvRelatorio.Columns["Nº"].FillWeight = 30;

                // Resumo no rodapé
                string resumo = $"{relatorio.Rows.Count} registo(s)";
                if (relatorio.Columns.Contains("Total"))
                {
                    string rotulo = TipoSelecionado == TipoRelatorio.Inventario ? "Valor em stock" : "Total";
                    resumo += $"   ·   {rotulo}: {Moeda.Formatar(relatorioBLL.SomarTotal(relatorio))}";
                }
                lblResumo.Text = resumo;

                lblDica.Text = TipoSelecionado == TipoRelatorio.VendasPorPeriodo
                    ? "Duplo clique numa venda para ver os produtos"
                    : "";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar o relatório: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Duplo clique numa venda: mostra os produtos dessa venda.
        private void dgvRelatorio_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || TipoSelecionado != TipoRelatorio.VendasPorPeriodo) return;

            int vendaId = Convert.ToInt32(dgvRelatorio.Rows[e.RowIndex].Cells["Nº"].Value);
            DataTable detalhes = vendaBLL.ListarDetalhesVenda(vendaId);

            StringBuilder texto = new StringBuilder();
            decimal total = 0;
            foreach (DataRow item in detalhes.Rows)
            {
                decimal totalItem = Convert.ToDecimal(item["TotalItem"]);
                total += totalItem;
                texto.AppendLine($"{item["Quantidade"]} x {item["ProdutoNome"]}   ({Moeda.Formatar(Convert.ToDecimal(item["PrecoUnitario"]))})   =  {Moeda.Formatar(totalItem)}");
            }
            texto.AppendLine();
            texto.AppendLine($"TOTAL: {Moeda.Formatar(total)}");

            MessageBox.Show(texto.ToString(), $"Venda nº {vendaId}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvRelatorio.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Ficheiro CSV (*.csv)|*.csv";
                dialogo.FileName = $"{cbTipo.Text} {DateTime.Now:yyyy-MM-dd}.csv".Replace("(", "").Replace(")", "");

                if (dialogo.ShowDialog() != DialogResult.OK) return;

                try
                {
                    ExportadorCsv.Exportar(dgvRelatorio, dialogo.FileName);
                    MessageBox.Show("Relatório exportado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao exportar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
