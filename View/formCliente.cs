using System;
using System.Data;
using System.Windows.Forms;
using Negocio;

namespace View
{
    public partial class formCliente : Form
    {
        private ClienteBLL clienteBLL = new ClienteBLL();

        // null = estamos a criar um cliente novo; com valor = estamos a editar esse cliente.
        private int? clienteIdSelecionado = null;

        public formCliente()
        {
            InitializeComponent();
        }

        private void formCliente_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
            PrepararNovoCliente();
        }

        // ---------------------------------------------------------------
        //  Grelha
        // ---------------------------------------------------------------

        private void AtualizarGrid()
        {
            string termo = txtBuscar.Text.Trim();

            dgvClientes.DataSource = string.IsNullOrEmpty(termo)
                ? clienteBLL.ListarClientes()
                : clienteBLL.BuscarClientePorNome(termo);

            ConfigurarColunas();
        }

        private void ConfigurarColunas()
        {
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvClientes.Columns.Contains("ClienteID"))
            {
                dgvClientes.Columns["ClienteID"].HeaderText = "Nº";
                dgvClientes.Columns["ClienteID"].FillWeight = 25;
            }
            if (dgvClientes.Columns.Contains("Endereco"))
                dgvClientes.Columns["Endereco"].HeaderText = "Endereço";
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AtualizarGrid();
        }

        // Ao clicar numa linha, os dados passam para o painel da direita (modo edição).
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // clique no cabeçalho

            DataGridViewRow linha = dgvClientes.Rows[e.RowIndex];

            clienteIdSelecionado = Convert.ToInt32(linha.Cells["ClienteID"].Value);
            txtNome.Text = linha.Cells["Nome"].Value.ToString();
            txtTelefone.Text = linha.Cells["Telefone"].Value.ToString();
            txtEndereco.Text = linha.Cells["Endereco"].Value.ToString();

            lblModo.Text = "Editar cliente";
            btnGuardar.Text = "Guardar alterações";
        }

        // ---------------------------------------------------------------
        //  Painel de detalhes
        // ---------------------------------------------------------------

        private void PrepararNovoCliente()
        {
            clienteIdSelecionado = null;
            txtNome.Clear();
            txtTelefone.Clear();
            txtEndereco.Clear();
            dgvClientes.ClearSelection();

            lblModo.Text = "Novo cliente";
            btnGuardar.Text = "Guardar";
            txtNome.Focus();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            PrepararNovoCliente();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string telefone = txtTelefone.Text.Trim();
            string endereco = txtEndereco.Text.Trim();

            try
            {
                // As validações estão no BLL (camada de negócio), não aqui no formulário.
                if (clienteIdSelecionado == null)
                {
                    clienteBLL.InserirCliente(nome, telefone, endereco);
                    MessageBox.Show("Cliente registado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    clienteBLL.AtualizarCliente(clienteIdSelecionado.Value, nome, telefone, endereco);
                    MessageBox.Show("Cliente actualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                AtualizarGrid();
                PrepararNovoCliente();
            }
            catch (ArgumentException ex)
            {
                // Dados inválidos (validação do BLL)
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao guardar o cliente: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteIdSelecionado == null)
            {
                MessageBox.Show("Selecione um cliente na lista para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Tem a certeza que deseja eliminar o cliente \"{txtNome.Text}\"?", "Confirmação",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                clienteBLL.DeletarCliente(clienteIdSelecionado.Value);
                MessageBox.Show("Cliente eliminado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarGrid();
                PrepararNovoCliente();
            }
            catch (InvalidOperationException ex)
            {
                // Regra de negócio (ex.: cliente com vendas): é um aviso, não um erro do sistema.
                MessageBox.Show(ex.Message, "Não é possível eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao eliminar o cliente: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
