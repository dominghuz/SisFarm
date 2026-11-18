using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dados
{
    public class VendaDAL: ConnectionToSql
    {
        // Regista uma venda COMPLETA numa única transacção:
        //   1. cria a venda
        //   2. para cada item: baixa o stock e grava o detalhe
        //   3. Commit -> fica tudo gravado | qualquer erro -> Rollback -> não fica nada
        // Assim nunca existe uma venda sem itens, nem stock baixado de uma venda que falhou.
        public int RegistrarVendaCompleta(int clienteId, decimal total, string status, List<ItemVenda> itens)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                using (SQLiteTransaction transacao = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Cabeçalho da venda
                        SQLiteCommand cmdVenda = new SQLiteCommand(
                            @"INSERT INTO Vendas (ClienteID, Total, Status)
                              VALUES (@ClienteID, @Total, @Status);
                              SELECT last_insert_rowid();", connection, transacao);
                        cmdVenda.Parameters.AddWithValue("@ClienteID", clienteId);
                        cmdVenda.Parameters.AddWithValue("@Total", total);
                        cmdVenda.Parameters.AddWithValue("@Status", status);
                        int vendaId = Convert.ToInt32(cmdVenda.ExecuteScalar());

                        foreach (ItemVenda item in itens)
                        {
                            // 2a. Baixa o stock. A condição "Estoque >= @Quantidade" garante que o stock
                            //     nunca fica negativo, mesmo que outro posto tenha vendido entretanto.
                            SQLiteCommand cmdStock = new SQLiteCommand(
                                @"UPDATE Produtos SET Estoque = Estoque - @Quantidade
                                  WHERE ProdutoID = @ProdutoID AND Estoque >= @Quantidade", connection, transacao);
                            cmdStock.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                            cmdStock.Parameters.AddWithValue("@ProdutoID", item.ProdutoID);

                            if (cmdStock.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException($"Stock insuficiente para \"{item.NomeProduto}\".");

                            // 2b. Se o stock chegou a zero, o produto passa a "Esgotado"
                            SQLiteCommand cmdStatus = new SQLiteCommand(
                                "UPDATE Produtos SET Status = 'Esgotado' WHERE ProdutoID = @ProdutoID AND Estoque = 0",
                                connection, transacao);
                            cmdStatus.Parameters.AddWithValue("@ProdutoID", item.ProdutoID);
                            cmdStatus.ExecuteNonQuery();

                            // 2c. Detalhe da venda
                            SQLiteCommand cmdDetalhe = new SQLiteCommand(
                                @"INSERT INTO DetalhesVendas (VendaID, ProdutoID, Quantidade, PrecoUnitario, TotalItem)
                                  VALUES (@VendaID, @ProdutoID, @Quantidade, @PrecoUnitario, @TotalItem)", connection, transacao);
                            cmdDetalhe.Parameters.AddWithValue("@VendaID", vendaId);
                            cmdDetalhe.Parameters.AddWithValue("@ProdutoID", item.ProdutoID);
                            cmdDetalhe.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                            cmdDetalhe.Parameters.AddWithValue("@PrecoUnitario", item.PrecoUnitario);
                            cmdDetalhe.Parameters.AddWithValue("@TotalItem", item.TotalItem);
                            cmdDetalhe.ExecuteNonQuery();
                        }

                        // 3. Tudo correu bem: grava definitivamente
                        transacao.Commit();
                        return vendaId;
                    }
                    catch
                    {
                        // Algo falhou: desfaz TUDO o que foi feito nesta transacção
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }


        // Método para listar todas as vendas
        public DataTable ListarVendas()
        {
            string query = @"SELECT V.VendaID, V.DataVenda, V.ClienteID, C.Nome AS ClienteNome, 
                                    V.Total, V.Status
                             FROM Vendas V
                             INNER JOIN Clientes C ON V.ClienteID = C.ClienteID";

            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Método para listar detalhes de uma venda
        public DataTable ListarDetalhesVenda(int vendaId)
        {
            string query = @"SELECT DV.DetalheID, DV.VendaID, DV.ProdutoID, P.Nome AS ProdutoNome,
                                    DV.Quantidade, DV.PrecoUnitario, DV.TotalItem
                             FROM DetalhesVendas DV
                             INNER JOIN Produtos P ON DV.ProdutoID = P.ProdutoID
                             WHERE DV.VendaID = @VendaID";

            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@VendaID", vendaId);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Método para buscar vendas por cliente
        public DataTable BuscarVendasPorCliente(int clienteId)
        {
            string query = @"SELECT V.VendaID, V.DataVenda, V.ClienteID, C.Nome AS ClienteNome, 
                                    V.Total, V.Status
                             FROM Vendas V
                             INNER JOIN Clientes C ON V.ClienteID = C.ClienteID
                             WHERE V.ClienteID = @ClienteID";

            using (SQLiteConnection connection = GetConnection())
            {
                SQLiteCommand cmd = new SQLiteCommand(query, connection);
                cmd.Parameters.AddWithValue("@ClienteID", clienteId);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
