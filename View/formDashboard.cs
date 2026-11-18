using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Dados;
using Negocio;

namespace View
{
    public partial class formDashboard : Form
    {
        private DashboardBLL dashboardBLL = new DashboardBLL();
        private Chart graficoFaturacao;

        public formDashboard()
        {
            InitializeComponent();

            Estilo.AplicarGrelha(dgvStock);
            Estilo.AplicarGrelha(dgvValidade);
            Estilo.AplicarGrelha(dgvUltimas);
            dgvStock.CellFormatting += dgvStock_CellFormatting;
            dgvValidade.CellFormatting += dgvValidade_CellFormatting;

            CriarGrafico();
        }

        private void formDashboard_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                CarregarCartoes();
                CarregarGrafico();

                dgvStock.DataSource = dashboardBLL.ProdutosStockBaixo();
                dgvValidade.DataSource = dashboardBLL.ProdutosAExpirar();
                dgvUltimas.DataSource = dashboardBLL.UltimasVendas();
                Estilo.FormatarColunasMoeda(dgvUltimas, "Total");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar o dashboard: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        //  Cartões de resumo
        // ---------------------------------------------------------------

        private void CarregarCartoes()
        {
            ResumoDashboard resumo = dashboardBLL.ObterResumo();

            lblCard1Valor.Text = Moeda.Formatar(resumo.FaturacaoHoje);
            lblCard1Detalhe.Text = $"{resumo.VendasHoje} venda(s) hoje";

            lblCard2Valor.Text = Moeda.Formatar(resumo.FaturacaoMes);
            lblCard2Detalhe.Text = $"{resumo.VendasMes} venda(s) este mês";

            lblCard3Valor.Text = $"{resumo.ProdutosStockBaixo} produto(s)";
            lblCard3Detalhe.Text = $"com stock ≤ {DashboardBLL.LimiteStockBaixo} · {resumo.ProdutosSemStock} sem stock";

            lblCard4Valor.Text = $"{resumo.ProdutosAExpirar} a expirar";
            lblCard4Detalhe.Text = $"em {DashboardBLL.DiasAlertaValidade} dias · {resumo.ProdutosExpirados} expirado(s)";
        }

        // ---------------------------------------------------------------
        //  Gráfico (System.Windows.Forms.DataVisualization, incluído no .NET Framework)
        // ---------------------------------------------------------------

        private void CriarGrafico()
        {
            graficoFaturacao = new Chart { Dock = DockStyle.Fill, BackColor = Estilo.FundoPainel };

            ChartArea area = new ChartArea("Principal") { BackColor = Estilo.FundoPainel };
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;                 // uma etiqueta por dia
            area.AxisX.IsLabelAutoFit = false;       // não desalinhar em duas linhas
            area.AxisX.LabelStyle.Font = new Font("Poppins", 7F);
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.LabelStyle.Font = new Font("Poppins", 7F);
            area.AxisY.LabelStyle.Format = "#,##0";
            graficoFaturacao.ChartAreas.Add(area);

            Series serie = new Series("Faturação")
            {
                ChartType = SeriesChartType.Column,
                Color = Estilo.Verde,
                IsValueShownAsLabel = false,
                Font = new Font("Poppins", 7F)
            };
            graficoFaturacao.Series.Add(serie);

            pnlGrafico.Controls.Add(graficoFaturacao);
        }

        private void CarregarGrafico()
        {
            Series serie = graficoFaturacao.Series["Faturação"];
            serie.Points.Clear();

            Dictionary<DateTime, decimal> faturacao = dashboardBLL.FaturacaoUltimosDias(7);
            foreach (KeyValuePair<DateTime, decimal> dia in faturacao)
            {
                int indice = serie.Points.AddXY(dia.Key.ToString("dd/MM"), dia.Value);
                serie.Points[indice].ToolTip = $"{dia.Key:dd/MM/yyyy}: {Moeda.Formatar(dia.Value)}";
                if (dia.Value > 0) serie.Points[indice].Label = dia.Value.ToString("#,##0"); // dias sem vendas ficam sem número
            }
        }

        // ---------------------------------------------------------------
        //  Cores de alerta nas grelhas
        // ---------------------------------------------------------------

        // Sem stock = vermelho; stock baixo = laranja
        private void dgvStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvStock.Columns.Contains("Stock")) return;

            int stock = Convert.ToInt32(dgvStock.Rows[e.RowIndex].Cells["Stock"].Value);
            e.CellStyle.ForeColor = stock == 0 ? Estilo.Vermelho : Estilo.Laranja;
        }

        // Expirado (dias < 0) = vermelho; a expirar em 30 dias = laranja
        private void dgvValidade_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvValidade.Columns.Contains("Dias")) return;

            int dias = Convert.ToInt32(dgvValidade.Rows[e.RowIndex].Cells["Dias"].Value);
            if (dias < 0) e.CellStyle.ForeColor = Estilo.Vermelho;
            else if (dias <= 30) e.CellStyle.ForeColor = Estilo.Laranja;
        }
    }
}
