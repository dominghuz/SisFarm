using System;
using System.Data;
using System.Data.SQLite;

namespace Dados
{
    // Números do resumo do dashboard, agrupados num objecto em vez de vários valores soltos.
    public class ResumoDashboard
    {
        public int VendasHoje { get; set; }
        public decimal FaturacaoHoje { get; set; }
        public int VendasMes { get; set; }
        public decimal FaturacaoMes { get; set; }
        public int ProdutosAtivos { get; set; }
        public int ProdutosStockBaixo { get; set; }
        public int ProdutosSemStock { get; set; }
        public int ProdutosAExpirar { get; set; }
        public int ProdutosExpirados { get; set; }
    }

    public class DashboardDAL : ConnectionToSql
    {
        // Datas no SQLite: date('now','localtime') = hoje; '+30 days', 'start of month', etc.
        public ResumoDashboard ObterResumo(int limiteStockBaixo, int diasAlertaValidade)
        {
            string query = @"
                SELECT
                  (SELECT COUNT(*)              FROM Vendas WHERE date(DataVenda) = date('now','localtime')),
                  (SELECT IFNULL(SUM(Total), 0) FROM Vendas WHERE date(DataVenda) = date('now','localtime')),
                  (SELECT COUNT(*)              FROM Vendas WHERE date(DataVenda) >= date('now','localtime','start of month')),
                  (SELECT IFNULL(SUM(Total), 0) FROM Vendas WHERE date(DataVenda) >= date('now','localtime','start of month')),
                  (SELECT COUNT(*) FROM Produtos WHERE Status = 'Ativo'),
                  (SELECT COUNT(*) FROM Produtos WHERE Estoque BETWEEN 1 AND @Limite),
                  (SELECT COUNT(*) FROM Produtos WHERE Estoque = 0),
                  (SELECT COUNT(*) FROM Produtos WHERE DataValidade IS NOT NULL
                       AND date(DataValidade) BETWEEN date('now','localtime')
                                                  AND date('now','localtime', '+' || @Dias || ' days')),
                  (SELECT COUNT(*) FROM Produtos WHERE DataValidade IS NOT NULL
                       AND date(DataValidade) < date('now','localtime'))";

            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@Limite", limiteStockBaixo);
                cmd.Parameters.AddWithValue("@Dias", diasAlertaValidade);

                connection.Open();
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    return new ResumoDashboard
                    {
                        VendasHoje = Convert.ToInt32(reader.GetValue(0)),
                        FaturacaoHoje = Convert.ToDecimal(reader.GetValue(1)),
                        VendasMes = Convert.ToInt32(reader.GetValue(2)),
                        FaturacaoMes = Convert.ToDecimal(reader.GetValue(3)),
                        ProdutosAtivos = Convert.ToInt32(reader.GetValue(4)),
                        ProdutosStockBaixo = Convert.ToInt32(reader.GetValue(5)),
                        ProdutosSemStock = Convert.ToInt32(reader.GetValue(6)),
                        ProdutosAExpirar = Convert.ToInt32(reader.GetValue(7)),
                        ProdutosExpirados = Convert.ToInt32(reader.GetValue(8))
                    };
                }
            }
        }

        // Total vendido por dia, a partir de uma data (só aparecem os dias com vendas).
        public DataTable FaturacaoPorDia(DateTime desde)
        {
            string query = @"SELECT date(DataVenda) AS Dia, SUM(Total) AS Total
                             FROM Vendas
                             WHERE date(DataVenda) >= @Desde
                             GROUP BY date(DataVenda)
                             ORDER BY Dia";
            return Consultar(query, ("@Desde", desde.ToString("yyyy-MM-dd")));
        }

        // Produtos com pouco ou nenhum stock, do mais crítico para o menos crítico.
        public DataTable ProdutosStockBaixo(int limite)
        {
            string query = @"SELECT Nome AS Produto, Estoque AS Stock, Status
                             FROM Produtos
                             WHERE Estoque <= @Limite
                             ORDER BY Estoque, Nome";
            return Consultar(query, ("@Limite", limite));
        }

        // Produtos expirados ou que expiram nos próximos N dias.
        public DataTable ProdutosAExpirar(int dias)
        {
            string query = @"SELECT Nome AS Produto, date(DataValidade) AS Validade, Estoque AS Stock,
                                    CAST(julianday(date(DataValidade)) - julianday(date('now','localtime')) AS INTEGER) AS Dias
                             FROM Produtos
                             WHERE DataValidade IS NOT NULL
                               AND date(DataValidade) <= date('now','localtime', '+' || @Dias || ' days')
                             ORDER BY date(DataValidade)";
            return Consultar(query, ("@Dias", dias));
        }

        public DataTable UltimasVendas(int quantidade)
        {
            string query = @"SELECT V.VendaID AS ""Nº"", strftime('%d/%m %H:%M', V.DataVenda) AS Data,
                                    C.Nome AS Cliente, V.Total
                             FROM Vendas V
                             INNER JOIN Clientes C ON V.ClienteID = C.ClienteID
                             ORDER BY V.VendaID DESC
                             LIMIT @Quantidade";
            return Consultar(query, ("@Quantidade", quantidade));
        }
    }
}
