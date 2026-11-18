using System;
using System.Windows.Forms;
using Negocio;

namespace View
{
    public partial class formFornecedor : Form
    {
        private FornecedorBLL fornecedorBLL = new FornecedorBLL();

        // null = estamos a criar um fornecedor novo; com valor = estamos a editar esse fornecedor.
        private int? fornecedorIdSelecionado = null;

        public formFornecedor()
        {
            InitializeComponent();
        }

        private void formFornecedor_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
            PrepararNovoFornecedor();
        }

        // ---------------------------------------------------------------
        //  Grelha
        // ---------------------------------------------------------------

        private void AtualizarGrid()
        {
            string termo = txtBuscar.Text.Trim();

            dgvFornecedores.DataSource = string.IsNullOrEmpty(termo)
                ? fornecedorBLL.ListarFornecedores()
                : fornecedorBLL.BuscarFornecedores(termo);

            ConfigurarColunas();
        }

        private void ConfigurarColunas()
        {
            dgvFornecedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvFornecedores.Columns.Contains("FornecedorID"))
            {
                dgvFornecedores.Columns["FornecedorID"].HeaderText = "Nº";
                dgvFornecedores.Columns["FornecedorID"].FillWeight = 25;
            }
            if (dgvFornecedores.Columns.Contains("Endereco"))
                dgvFornecedores.Columns["Endereco"].HeaderText = "Endereço";
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AtualizarGrid();
        }

        // Ao clicar numa linha, os dados passam para o painel da direita (modo edição).
        private void dgvFornecedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // clique no cabeçalho

            DataGridViewRow linha = dgvFornecedores.Rows[e.RowIndex];

            fornecedorIdSelecionado = Convert.ToInt32(linha.Cells["FornecedorID"].Value);
            txtNome.Text = linha.Cells["Nome"].Value.ToString();
            txtTelefone.Text = linha.Cells["Telefone"].Value.ToString();
            txtNIF.Text = linha.Cells["NIF"].Value.ToString();
            txtEndereco.Text = linha.Cells["Endereco"].Value.ToString();

            lblModo.Text = "Editar fornecedor";
            btnGuardar.Text = "Guardar alterações";
        }

        // ---------------------------------------------------------------
        //  Painel de detalhes
        // ---------------------------------------------------------------

        private void PrepararNovoFornecedor()
        {
            fornecedorIdSelecionado = null;
            txtNome.Clear();
            txtTelefone.Clear();
            txtNIF.Clear();
            txtEndereco.Clear();
            dgvFornecedores.ClearSelection();

            lblModo.Text = "Novo fornecedor";
            btnGuardar.Text = "Guardar";
            txtNome.Focus();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            PrepararNovoFornecedor();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string telefone = txtTelefone.Text.Trim();
            string nif = txtNIF.Text.Trim();
            string endereco = txtEndereco.Text.Trim();

            try
            {
                // As validações (nome e NIF obrigatórios, tamanho do NIF) estão no BLL.
                if (fornecedorIdSelecionado == null)
                {
                    fornecedorBLL.InserirFornecedor(nome, telefone, endereco, nif);
                    MessageBox.Show("Fornecedor registado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    fornecedorBLL.AtualizarFornecedor(fornecedorIdSelecionado.Value, nome, telefone, endereco, nif);
                    MessageBox.Show("Fornecedor actualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                AtualizarGrid();
                PrepararNovoFornecedor();
            }
            catch (ArgumentException ex)
            {
                // Dados inválidos (validação do BLL)
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex.Message.Contains("UNIQUE"))
            {
                // A coluna NIF é UNIQUE na base de dados.
                MessageBox.Show("Já existe um fornecedor com este NIF.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao guardar o fornecedor: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (fornecedorIdSelecionado == null)
            {
                MessageBox.Show("Selecione um fornecedor na lista para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Tem a certeza que deseja eliminar o fornecedor \"{txtNome.Text}\"?", "Confirmação",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                fornecedorBLL.DeletarFornecedor(fornecedorIdSelecionado.Value);
                MessageBox.Show("Fornecedor eliminado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarGrid();
                PrepararNovoFornecedor();
            }
            catch (InvalidOperationException ex)
            {
                // Regra de negócio (ex.: fornecedor com produtos): é um aviso, não um erro do sistema.
                MessageBox.Show(ex.Message, "Não é possível eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao eliminar o fornecedor: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
