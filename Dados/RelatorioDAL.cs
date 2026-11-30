using System;
using System.Data;

namespace Dados
{
    // Consultas só de leitura para os relatórios.
    //
    // Período: DataVenda >= @De AND DataVenda < (@Ate + 1 dia).
    // Assim entram as vendas do último dia a qualquer hora (ex.: 23:59).
    //
    // No SQL Server, numa consulta com GROUP BY, todas as colunas do SELECT que não são
    // SUM/COUNT/... têm de aparecer também no GROUP BY (o SQLite era mais permissivo).
    public class RelatorioDAL : ConnectionToSql
    {
        public DataTable VendasPorPeriodo(DateTime de, DateTime ate)
        {
            string query = @"SELECT V.VendaID AS [Nº], V.DataVenda AS Data, C.Nome AS Cliente,
                                    (SELECT SUM(D.Quantidade) FROM DetalhesVendas D WHERE D.VendaID = V.VendaID) AS Unidades,
                                    V.Total, V.Status
                             FROM Vendas V
                             INNER JOIN Clientes C ON V.ClienteID = C.ClienteID
                             WHERE V.DataVenda >= @De AND V.DataVenda < @Ate
                             ORDER BY V.DataVenda DESC";
            return Consultar(query, Periodo(de, ate));
        }

        public DataTable ProdutosMaisVendidos(DateTime de, DateTime ate)
        {
            string query = @"SELECT P.Nome AS Produto, Cat.Nome AS Categoria,
                                    SUM(D.Quantidade) AS Unidades, SUM(D.TotalItem) AS Total
                             FROM DetalhesVendas D
                             INNER JOIN Vendas V     ON D.VendaID = V.VendaID
                             INNER JOIN Produtos P   ON D.ProdutoID = P.ProdutoID
                             INNER JOIN Categorias Cat ON P.CategoriaID = Cat.CategoriaID
                             WHERE V.DataVenda >= @De AND V.DataVenda < @Ate
                             GROUP BY P.ProdutoID, P.Nome, Cat.Nome
                             ORDER BY Unidades DESC, Total DESC";
            return Consultar(query, Periodo(de, ate));
        }

        public DataTable VendasPorCliente(DateTime de, DateTime ate)
        {
            string query = @"SELECT C.Nome AS Cliente, COUNT(V.VendaID) AS Vendas, SUM(V.Total) AS Total
                             FROM Vendas V
                             INNER JOIN Clientes C ON V.ClienteID = C.ClienteID
                             WHERE V.DataVenda >= @De AND V.DataVenda < @Ate
                             GROUP BY C.ClienteID, C.Nome
                             ORDER BY Total DESC";
            return Consultar(query, Periodo(de, ate));
        }

        public DataTable VendasPorCategoria(DateTime de, DateTime ate)
        {
            string query = @"SELECT Cat.Nome AS Categoria, SUM(D.Quantidade) AS Unidades, SUM(D.TotalItem) AS Total
                             FROM DetalhesVendas D
                             INNER JOIN Vendas V       ON D.VendaID = V.VendaID
                             INNER JOIN Produtos P     ON D.ProdutoID = P.ProdutoID
                             INNER JOIN Categorias Cat ON P.CategoriaID = Cat.CategoriaID
                             WHERE V.DataVenda >= @De AND V.DataVenda < @Ate
                             GROUP BY Cat.CategoriaID, Cat.Nome
                             ORDER BY Total DESC";
            return Consultar(query, Periodo(de, ate));
        }

        // Inventário: não depende de datas, mostra o stock actual e o seu valor.
        public DataTable Inventario()
        {
            string query = @"SELECT P.Nome AS Produto, Cat.Nome AS Categoria, F.Nome AS Fornecedor,
                                    P.Estoque AS Stock, P.Preco AS Preco, (P.Estoque * P.Preco) AS Total,
                                    FORMAT(P.DataValidade, 'dd/MM/yyyy') AS Validade, P.Status
                             FROM Produtos P
                             INNER JOIN Categorias Cat  ON P.CategoriaID = Cat.CategoriaID
                             INNER JOIN Fornecedores F  ON P.FornecedorID = F.FornecedorID
                             ORDER BY Cat.Nome, P.Nome";
            return Consultar(query);
        }

        private static (string, object)[] Periodo(DateTime de, DateTime ate)
        {
            return new (string, object)[]
            {
                ("@De", de.Date),
                ("@Ate", ate.Date.AddDays(1))
            };
        }
    }
}
