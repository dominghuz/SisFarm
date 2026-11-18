using System;
using System.Collections.Generic;
using System.Data;
using Dados;

namespace Negocio
{
    public class DashboardBLL
    {
        // Regras do negócio num só sítio: se a farmácia quiser outro limite, muda-se aqui.
        public const int LimiteStockBaixo = 10;
        public const int DiasAlertaValidade = 60;

        private DashboardDAL dashboardDAL = new DashboardDAL();

        public ResumoDashboard ObterResumo()
        {
            return dashboardDAL.ObterResumo(LimiteStockBaixo, DiasAlertaValidade);
        }

        // Faturação dos últimos N dias, INCLUINDO os dias sem vendas (com 0),
        // para o gráfico mostrar todos os dias seguidos.
        public Dictionary<DateTime, decimal> FaturacaoUltimosDias(int dias)
        {
            DateTime inicio = DateTime.Today.AddDays(-(dias - 1));

            // Começa com todos os dias a zero...
            var resultado = new Dictionary<DateTime, decimal>();
            for (int i = 0; i < dias; i++)
                resultado[inicio.AddDays(i)] = 0;

            // ...e preenche os dias que tiveram vendas.
            foreach (DataRow linha in dashboardDAL.FaturacaoPorDia(inicio).Rows)
            {
                DateTime dia = DateTime.Parse(linha["Dia"].ToString());
                resultado[dia] = Convert.ToDecimal(linha["Total"]);
            }

            return resultado;
        }

        public DataTable ProdutosStockBaixo()
        {
            return dashboardDAL.ProdutosStockBaixo(LimiteStockBaixo);
        }

        public DataTable ProdutosAExpirar()
        {
            return dashboardDAL.ProdutosAExpirar(DiasAlertaValidade);
        }

        public DataTable UltimasVendas()
        {
            return dashboardDAL.UltimasVendas(8);
        }
    }
}
