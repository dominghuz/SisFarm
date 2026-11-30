using System;
using System.Data;
using System.Data.SqlClient;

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
        // Datas no SQL Server:
        //   CAST(GETDATE() AS DATE)      = hoje (sem horas)
        //   DATEADD(DAY, 30, data)       = data + 30 dias
        //   DATEFROMPARTS(ano, mês, 1)   = dia 1 do mês
        //   CAST(DataVenda AS DATE)      = só a parte da data (tira as horas)
        public ResumoDashboard ObterResumo(int limiteStockBaixo, int diasAlertaValidade)
        {
            string query = @"
                SELECT
                  (SELECT COUNT(*)              FROM Vendas WHERE CAST(DataVenda AS DATE) = CAST(GETDATE() AS DATE)),
                  (SELECT ISNULL(SUM(Total), 0) FROM Vendas WHERE CAST(DataVenda AS DATE) = CAST(GETDATE() AS DATE)),
                  (SELECT COUNT(*)              FROM Vendas WHERE DataVenda >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)),
                  (SELECT ISNULL(SUM(Total), 0) FROM Vendas WHERE DataVenda >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)),
                  (SELECT COUNT(*) FROM Produtos WHERE Status = 'Ativo'),
                  (SELECT COUNT(*) FROM Produtos WHERE Estoque BETWEEN 1 AND @Limite),
                  (SELECT COUNT(*) FROM Produtos WHERE Estoque = 0),
                  (SELECT COUNT(*) FROM Produtos WHERE DataValidade IS NOT NULL
                       AND CAST(DataValidade AS DATE) BETWEEN CAST(GETDATE() AS DATE)
                                                          AND DATEADD(DAY, @Dias, CAST(GETDATE() AS DATE))),
                  (SELECT COUNT(*) FROM Produtos WHERE DataValidade IS NOT NULL
                       AND CAST(DataValidade AS DATE) < CAST(GETDATE() AS DATE))";

            using (SqlConnection connection = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Limite", limiteStockBaixo);
                cmd.Parameters.AddWithValue("@Dias", diasAlertaValidade);

                connection.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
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
            string query = @"SELECT CAST(DataVenda AS DATE) AS Dia, SUM(Total) AS Total
                             FROM Vendas
                             WHERE DataVenda >= @Desde
                             GROUP BY CAST(DataVenda AS DATE)
                             ORDER BY Dia";
            return Consultar(query, ("@Desde", desde.Date));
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
            // DATEDIFF(DAY, hoje, validade) = nº de dias até expirar (negativo se já expirou).
            string query = @"SELECT Nome AS Produto, FORMAT(DataValidade, 'dd/MM/yyyy') AS Validade, Estoque AS Stock,
                                    DATEDIFF(DAY, CAST(GETDATE() AS DATE), DataValidade) AS Dias
                             FROM Produtos
                             WHERE DataValidade IS NOT NULL
                               AND CAST(DataValidade AS DATE) <= DATEADD(DAY, @Dias, CAST(GETDATE() AS DATE))
                             ORDER BY DataValidade";
            return Consultar(query, ("@Dias", dias));
        }

        public DataTable UltimasVendas(int quantidade)
        {
            // TOP (n) é a forma do SQL Server de limitar o nº de linhas (noutras BDs é LIMIT n).
            string query = @"SELECT TOP (@Quantidade) V.VendaID AS [Nº], FORMAT(V.DataVenda, 'dd/MM HH:mm') AS Data,
                                    C.Nome AS Cliente, V.Total
                             FROM Vendas V
                             INNER JOIN Clientes C ON V.ClienteID = C.ClienteID
                             ORDER BY V.VendaID DESC";
            return Consultar(query, ("@Quantidade", quantidade));
        }
    }
}
