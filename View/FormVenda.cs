using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Dados;
using Negocio;

namespace View
{
    public partial class FormVenda : Form
    {
        private VendaBLL vendaBLL = new VendaBLL();
        private ProdutoBLL produtoBLL = new ProdutoBLL();
        private ClienteBLL clienteBLL = new ClienteBLL();

        private DataTable itensVenda = new DataTable(); // "Carrinho": itens da venda ainda não gravada

        public FormVenda()
        {
            InitializeComponent();
            InicializarTabelaItensVenda();
            CarregarClientes();
            CarregarProdutos();
        }

        private void InicializarTabelaItensVenda()
        {
            itensVenda.Columns.Add("ProdutoID", typeof(int));
            itensVenda.Columns.Add("Produto", typeof(string));
            itensVenda.Columns.Add("Quantidade", typeof(int));
            itensVenda.Columns.Add("Preço Unitário", typeof(decimal));
            itensVenda.Columns.Add("Total", typeof(decimal));
            dgvItensVenda.DataSource = itensVenda; // Vincular a tabela ao DataGridView

            dgvItensVenda.AllowUserToAddRows = false;
            dgvItensVenda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItensVenda.MultiSelect = false;

            // Valores em Kwanza
            Moeda.FormatarColuna(dgvItensVenda.Columns["Preço Unitário"]);
            Moeda.FormatarColuna(dgvItensVenda.Columns["Total"]);
            dgvItensVenda.Columns["ProdutoID"].Visible = false;
            AtualizarTotal();
        }

        private void CarregarClientes()
        {
            DataTable clientes = clienteBLL.ListarClientes();
            cmbClientes.DataSource = clientes;
            cmbClientes.DisplayMember = "Nome";
            cmbClientes.ValueMember = "ClienteID";
        }

        private void CarregarProdutos()
        {
            // Só aparecem os produtos que se podem vender (activos, com stock e dentro da validade).
            // "Descricao" mostra o nome e o stock disponível.
            DataTable produtos = produtoBLL.ListarProdutosParaVenda();
            cmbProdutos.DataSource = produtos;
            cmbProdutos.DisplayMember = "Descricao";
            cmbProdutos.ValueMember = "ProdutoID";
        }

        // O total é sempre recalculado a partir dos itens (nunca acumulado à mão).
        private decimal CalcularTotal()
        {
            return itensVenda.AsEnumerable().Sum(row => row.Field<decimal>("Total"));
        }

        private void AtualizarTotal()
        {
            lblTotalVenda.Text = $"Total: {Moeda.Formatar(CalcularTotal())}";
        }

        private void AdicionarItem()
        {
            if (!(cmbProdutos.SelectedItem is DataRowView produto))
            {
                MessageBox.Show("Selecione um produto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtQuantidade.Text, out int quantidade) || quantidade <= 0)
            {
                MessageBox.Show("Insira uma quantidade maior que zero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int produtoId = Convert.ToInt32(produto["ProdutoID"]); // no SQLite os IDs vêm como long (Int64)
            string nome = produto["Nome"].ToString();
            decimal preco = Convert.ToDecimal(produto["Preco"]);
            int stock = Convert.ToInt32(produto["Estoque"]);

            // Se o produto já está no carrinho, soma à mesma linha em vez de criar outra.
            DataRow linhaExistente = itensVenda.AsEnumerable().FirstOrDefault(r => r.Field<int>("ProdutoID") == produtoId);
            int quantidadeNoCarrinho = linhaExistente == null ? 0 : linhaExistente.Field<int>("Quantidade");

            // Aviso imediato para o operador. A verificação definitiva é feita no BLL ao concluir a venda.
            if (quantidadeNoCarrinho + quantidade > stock)
            {
                MessageBox.Show($"Stock insuficiente para \"{nome}\".\nDisponível: {stock} | No carrinho: {quantidadeNoCarrinho}",
                    "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (linhaExistente == null)
            {
                itensVenda.Rows.Add(produtoId, nome, quantidade, preco, quantidade * preco);
            }
            else
            {
                int novaQuantidade = quantidadeNoCarrinho + quantidade;
                linhaExistente["Quantidade"] = novaQuantidade;
                linhaExistente["Total"] = novaQuantidade * preco;
            }

            txtQuantidade.Clear();
            AtualizarTotal();
        }

        private void RemoverItem()
        {
            if (!(dgvItensVenda.CurrentRow?.DataBoundItem is DataRowView linha))
            {
                MessageBox.Show("Selecione na lista o item a remover.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Remove a linha de dados ligada à linha seleccionada (funciona mesmo com a grelha ordenada).
            itensVenda.Rows.Remove(linha.Row);
            AtualizarTotal();
        }

        private void ConcluirVenda()
        {
            if (cmbClientes.SelectedValue == null)
            {
                MessageBox.Show("Selecione um cliente para finalizar a venda.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Converte as linhas do carrinho em objectos ItemVenda para enviar ao BLL.
            List<ItemVenda> itens = itensVenda.AsEnumerable()
                .Select(r => new ItemVenda
                {
                    ProdutoID = r.Field<int>("ProdutoID"),
                    NomeProduto = r.Field<string>("Produto"),
                    Quantidade = r.Field<int>("Quantidade")
                })
                .ToList();

            try
            {
                int clienteId = Convert.ToInt32(cmbClientes.SelectedValue);

                // O BLL valida tudo (stock, status, validade, preços) e grava numa única transacção.
                int vendaId = vendaBLL.FinalizarVenda(clienteId, itens);

                MessageBox.Show($"Venda nº {vendaId} registada com sucesso!\nTotal: {Moeda.Formatar(CalcularTotal())}",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparFormulario();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                // Regra de negócio (ex.: stock insuficiente): nada foi gravado.
                MessageBox.Show(ex.Message + "\n\nA venda não foi registada.", "Não é possível concluir",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CarregarProdutos(); // o stock pode ter mudado
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao finalizar a venda: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparFormulario()
        {
            itensVenda.Clear();
            txtQuantidade.Clear();
            CarregarProdutos(); // actualiza o stock mostrado na lista
            if (cmbClientes.Items.Count > 0) cmbClientes.SelectedIndex = 0;
            AtualizarTotal();
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            AdicionarItem();
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            RemoverItem();
        }

        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            ConcluirVenda();
        }
    }
}
