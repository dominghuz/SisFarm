using System;
using System.Data;
using Dados;

namespace Negocio
{
    // Tipos de relatório disponíveis. Um enum evita comparar textos ("Vendas por período"...).
    public enum TipoRelatorio
    {
        VendasPorPeriodo,
        ProdutosMaisVendidos,
        VendasPorCliente,
        VendasPorCategoria,
        Inventario
    }

    public class RelatorioBLL
    {
        private RelatorioDAL relatorioDAL = new RelatorioDAL();

        public DataTable Gerar(TipoRelatorio tipo, DateTime de, DateTime ate)
        {
            if (de.Date > ate.Date)
                throw new ArgumentException("A data inicial não pode ser depois da data final.");

            switch (tipo)
            {
                case TipoRelatorio.VendasPorPeriodo:     return relatorioDAL.VendasPorPeriodo(de, ate);
                case TipoRelatorio.ProdutosMaisVendidos: return relatorioDAL.ProdutosMaisVendidos(de, ate);
                case TipoRelatorio.VendasPorCliente:     return relatorioDAL.VendasPorCliente(de, ate);
                case TipoRelatorio.VendasPorCategoria:   return relatorioDAL.VendasPorCategoria(de, ate);
                case TipoRelatorio.Inventario:           return relatorioDAL.Inventario();
                default: throw new ArgumentOutOfRangeException(nameof(tipo));
            }
        }

        // O inventário mostra o stock actual, por isso não usa o filtro de datas.
        public bool UsaPeriodo(TipoRelatorio tipo)
        {
            return tipo != TipoRelatorio.Inventario;
        }

        // Soma da coluna "Total" do relatório (0 se não existir).
        public decimal SomarTotal(DataTable relatorio)
        {
            if (!relatorio.Columns.Contains("Total")) return 0;

            decimal soma = 0;
            foreach (DataRow linha in relatorio.Rows)
                if (linha["Total"] != DBNull.Value)
                    soma += Convert.ToDecimal(linha["Total"]);
            return soma;
        }
    }
}
