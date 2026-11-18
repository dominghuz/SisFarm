using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dados;

namespace Negocio
{
    public class VendaBLL
    {
        private VendaDAL vendaDAL = new VendaDAL();
        private ProdutoDAL produtoDAL = new ProdutoDAL();

        // Finaliza uma venda aplicando TODAS as regras de negócio antes de gravar.
        // Devolve o número (ID) da venda criada.
        public int FinalizarVenda(int clienteId, List<ItemVenda> itens)
        {
            if (clienteId <= 0) throw new ArgumentException("Selecione um cliente.");
            if (itens == null || itens.Count == 0) throw new ArgumentException("Adicione pelo menos um produto à venda.");
            if (itens.Any(i => i.Quantidade <= 0)) throw new ArgumentException("A quantidade de cada produto deve ser maior que zero.");

            // Se o mesmo produto aparecer em várias linhas, junta numa só (LINQ: GroupBy).
            List<ItemVenda> itensAgrupados = itens
                .GroupBy(i => i.ProdutoID)
                .Select(g => new ItemVenda
                {
                    ProdutoID = g.Key,
                    NomeProduto = g.First().NomeProduto,
                    Quantidade = g.Sum(i => i.Quantidade)
                })
                .ToList();

            // Confirma cada produto na base de dados (não se confia nos dados que vêm do ecrã).
            foreach (ItemVenda item in itensAgrupados)
            {
                DataTable tabela = produtoDAL.BuscarProdutoPorID(item.ProdutoID);
                if (tabela.Rows.Count == 0)
                    throw new InvalidOperationException($"O produto \"{item.NomeProduto}\" já não existe.");

                DataRow produto = tabela.Rows[0];
                string status = produto["Status"].ToString();
                int stock = Convert.ToInt32(produto["Estoque"]);

                if (status != "Ativo")
                    throw new InvalidOperationException($"O produto \"{item.NomeProduto}\" não está disponível para venda (status: {status}).");

                if (produto["DataValidade"] != DBNull.Value && Convert.ToDateTime(produto["DataValidade"]).Date < DateTime.Today)
                    throw new InvalidOperationException($"O produto \"{item.NomeProduto}\" está fora do prazo de validade e não pode ser vendido.");

                if (item.Quantidade > stock)
                    throw new InvalidOperationException($"Stock insuficiente para \"{item.NomeProduto}\": pediu {item.Quantidade}, há {stock}.");

                // O preço vem sempre da base de dados.
                item.PrecoUnitario = Convert.ToDecimal(produto["Preco"]);
            }

            decimal total = itensAgrupados.Sum(i => i.TotalItem);

            // A gravação (venda + itens + baixa de stock) é feita numa única transacção no DAL.
            return vendaDAL.RegistrarVendaCompleta(clienteId, total, "Finalizada", itensAgrupados);
        }

        // Método para listar todas as vendas
        public DataTable ListarVendas()
        {
            return vendaDAL.ListarVendas();
        }

        // Método para listar detalhes de uma venda
        public DataTable ListarDetalhesVenda(int vendaId)
        {
            if (vendaId <= 0) throw new ArgumentException("ID da venda inválido.");
            return vendaDAL.ListarDetalhesVenda(vendaId);
        }

        // Método para buscar vendas por cliente
        public DataTable BuscarVendasPorCliente(int clienteId)
        {
            if (clienteId <= 0) throw new ArgumentException("ID do cliente inválido.");
            return vendaDAL.BuscarVendasPorCliente(clienteId);
        }
    }
}
