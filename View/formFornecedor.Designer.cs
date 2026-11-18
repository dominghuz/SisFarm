namespace View
{
    partial class formFornecedor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.txtBuscar = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnNovo = new Guna.UI2.WinForms.Guna2Button();
            this.btnEliminar = new Guna.UI2.WinForms.Guna2Button();
            this.dgvFornecedores = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlDetalhes = new Guna.UI2.WinForms.Guna2Panel();
            this.lblModo = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.txtTelefone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNIF = new System.Windows.Forms.Label();
            this.txtNIF = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEndereco = new System.Windows.Forms.Label();
            this.txtEndereco = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnLimpar = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFornecedores)).BeginInit();
            this.pnlDetalhes.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(25, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Fornecedores";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Gerencie os seus fornecedores";
            //
            // txtBuscar
            //
            this.txtBuscar.BorderRadius = 10;
            this.txtBuscar.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBuscar.DefaultText = "";
            this.txtBuscar.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.txtBuscar.IconLeft = global::View.Properties.Resources.search;
            this.txtBuscar.Location = new System.Drawing.Point(30, 95);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.PasswordChar = '\0';
            this.txtBuscar.PlaceholderText = "Procurar por nome ou NIF...";
            this.txtBuscar.SelectedText = "";
            this.txtBuscar.Size = new System.Drawing.Size(340, 40);
            this.txtBuscar.TabIndex = 2;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            //
            // btnNovo
            //
            this.btnNovo.BorderRadius = 10;
            this.btnNovo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.btnNovo.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.btnNovo.ForeColor = System.Drawing.Color.White;
            this.btnNovo.Location = new System.Drawing.Point(385, 95);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(165, 40);
            this.btnNovo.TabIndex = 3;
            this.btnNovo.Text = "Novo Fornecedor";
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            //
            // btnEliminar
            //
            this.btnEliminar.BorderRadius = 10;
            this.btnEliminar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEliminar.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(565, 95);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(105, 40);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            //
            // dgvFornecedores
            //
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvFornecedores.AllowUserToAddRows = false;
            this.dgvFornecedores.AllowUserToDeleteRows = false;
            this.dgvFornecedores.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFornecedores.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFornecedores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFornecedores.ColumnHeadersHeight = 35;
            this.dgvFornecedores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Poppins", 7.8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(235)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFornecedores.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvFornecedores.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvFornecedores.Location = new System.Drawing.Point(30, 150);
            this.dgvFornecedores.MultiSelect = false;
            this.dgvFornecedores.Name = "dgvFornecedores";
            this.dgvFornecedores.ReadOnly = true;
            this.dgvFornecedores.RowHeadersVisible = false;
            this.dgvFornecedores.RowHeadersWidth = 51;
            this.dgvFornecedores.RowTemplate.Height = 24;
            this.dgvFornecedores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFornecedores.Size = new System.Drawing.Size(640, 475);
            this.dgvFornecedores.TabIndex = 5;
            this.dgvFornecedores.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvFornecedores.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvFornecedores.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvFornecedores.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvFornecedores.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvFornecedores.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvFornecedores.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvFornecedores.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.dgvFornecedores.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvFornecedores.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.dgvFornecedores.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvFornecedores.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvFornecedores.ThemeStyle.HeaderStyle.Height = 35;
            this.dgvFornecedores.ThemeStyle.ReadOnly = true;
            this.dgvFornecedores.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvFornecedores.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvFornecedores.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Poppins", 7.8F);
            this.dgvFornecedores.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvFornecedores.ThemeStyle.RowsStyle.Height = 24;
            this.dgvFornecedores.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(235)))), ((int)(((byte)(227)))));
            this.dgvFornecedores.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvFornecedores.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFornecedores_CellClick);
            //
            // pnlDetalhes
            //
            this.pnlDetalhes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetalhes.BorderRadius = 10;
            this.pnlDetalhes.Controls.Add(this.lblModo);
            this.pnlDetalhes.Controls.Add(this.lblNome);
            this.pnlDetalhes.Controls.Add(this.txtNome);
            this.pnlDetalhes.Controls.Add(this.lblTelefone);
            this.pnlDetalhes.Controls.Add(this.txtTelefone);
            this.pnlDetalhes.Controls.Add(this.lblNIF);
            this.pnlDetalhes.Controls.Add(this.txtNIF);
            this.pnlDetalhes.Controls.Add(this.lblEndereco);
            this.pnlDetalhes.Controls.Add(this.txtEndereco);
            this.pnlDetalhes.Controls.Add(this.btnGuardar);
            this.pnlDetalhes.Controls.Add(this.btnLimpar);
            this.pnlDetalhes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.pnlDetalhes.Location = new System.Drawing.Point(690, 95);
            this.pnlDetalhes.Name = "pnlDetalhes";
            this.pnlDetalhes.Size = new System.Drawing.Size(300, 530);
            this.pnlDetalhes.TabIndex = 6;
            //
            // lblModo
            //
            this.lblModo.AutoSize = true;
            this.lblModo.BackColor = System.Drawing.Color.Transparent;
            this.lblModo.Font = new System.Drawing.Font("Poppins", 12F, System.Drawing.FontStyle.Bold);
            this.lblModo.Location = new System.Drawing.Point(18, 15);
            this.lblModo.Name = "lblModo";
            this.lblModo.TabIndex = 0;
            this.lblModo.Text = "Novo fornecedor";
            //
            // lblNome
            //
            this.lblNome.AutoSize = true;
            this.lblNome.BackColor = System.Drawing.Color.Transparent;
            this.lblNome.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblNome.Location = new System.Drawing.Point(18, 65);
            this.lblNome.Name = "lblNome";
            this.lblNome.TabIndex = 1;
            this.lblNome.Text = "Nome *";
            //
            // txtNome
            //
            this.txtNome.BorderRadius = 10;
            this.txtNome.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNome.DefaultText = "";
            this.txtNome.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNome.Location = new System.Drawing.Point(20, 90);
            this.txtNome.MaxLength = 100;
            this.txtNome.Name = "txtNome";
            this.txtNome.PasswordChar = '\0';
            this.txtNome.PlaceholderText = "Nome do fornecedor";
            this.txtNome.SelectedText = "";
            this.txtNome.Size = new System.Drawing.Size(260, 36);
            this.txtNome.TabIndex = 2;
            //
            // lblTelefone
            //
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.BackColor = System.Drawing.Color.Transparent;
            this.lblTelefone.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblTelefone.Location = new System.Drawing.Point(18, 140);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.TabIndex = 3;
            this.lblTelefone.Text = "Telefone";
            //
            // txtTelefone
            //
            this.txtTelefone.BorderRadius = 10;
            this.txtTelefone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelefone.DefaultText = "";
            this.txtTelefone.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.txtTelefone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTelefone.Location = new System.Drawing.Point(20, 165);
            this.txtTelefone.MaxLength = 20;
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.PasswordChar = '\0';
            this.txtTelefone.PlaceholderText = "Ex.: 923 000 000";
            this.txtTelefone.SelectedText = "";
            this.txtTelefone.Size = new System.Drawing.Size(260, 36);
            this.txtTelefone.TabIndex = 4;
            //
            // lblNIF
            //
            this.lblNIF.AutoSize = true;
            this.lblNIF.BackColor = System.Drawing.Color.Transparent;
            this.lblNIF.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblNIF.Location = new System.Drawing.Point(18, 215);
            this.lblNIF.Name = "lblNIF";
            this.lblNIF.TabIndex = 5;
            this.lblNIF.Text = "NIF *";
            //
            // txtNIF
            //
            this.txtNIF.BorderRadius = 10;
            this.txtNIF.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNIF.DefaultText = "";
            this.txtNIF.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.txtNIF.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNIF.Location = new System.Drawing.Point(20, 240);
            this.txtNIF.MaxLength = 14;
            this.txtNIF.Name = "txtNIF";
            this.txtNIF.PasswordChar = '\0';
            this.txtNIF.PlaceholderText = "Número de Identificação Fiscal";
            this.txtNIF.SelectedText = "";
            this.txtNIF.Size = new System.Drawing.Size(260, 36);
            this.txtNIF.TabIndex = 6;
            //
            // lblEndereco
            //
            this.lblEndereco.AutoSize = true;
            this.lblEndereco.BackColor = System.Drawing.Color.Transparent;
            this.lblEndereco.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblEndereco.Location = new System.Drawing.Point(18, 290);
            this.lblEndereco.Name = "lblEndereco";
            this.lblEndereco.TabIndex = 7;
            this.lblEndereco.Text = "Endereço";
            //
            // txtEndereco
            //
            this.txtEndereco.BorderRadius = 10;
            this.txtEndereco.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEndereco.DefaultText = "";
            this.txtEndereco.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.txtEndereco.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEndereco.Location = new System.Drawing.Point(20, 315);
            this.txtEndereco.MaxLength = 200;
            this.txtEndereco.Multiline = true;
            this.txtEndereco.Name = "txtEndereco";
            this.txtEndereco.PasswordChar = '\0';
            this.txtEndereco.PlaceholderText = "Bairro, rua, nº...";
            this.txtEndereco.SelectedText = "";
            this.txtEndereco.Size = new System.Drawing.Size(260, 70);
            this.txtEndereco.TabIndex = 8;
            //
            // btnGuardar
            //
            this.btnGuardar.BorderRadius = 10;
            this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.btnGuardar.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(20, 410);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(260, 40);
            this.btnGuardar.TabIndex = 9;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            //
            // btnLimpar
            //
            this.btnLimpar.BorderRadius = 10;
            this.btnLimpar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(227)))), ((int)(((byte)(215)))));
            this.btnLimpar.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.btnLimpar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnLimpar.Location = new System.Drawing.Point(20, 460);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(260, 40);
            this.btnLimpar.TabIndex = 10;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.Click += new System.EventHandler(this.btnNovo_Click);
            //
            // formFornecedor
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1017, 655);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dgvFornecedores);
            this.Controls.Add(this.pnlDetalhes);
            this.Name = "formFornecedor";
            this.Text = "Fornecedores";
            this.Load += new System.EventHandler(this.formFornecedor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFornecedores)).EndInit();
            this.pnlDetalhes.ResumeLayout(false);
            this.pnlDetalhes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2Button btnNovo;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private Guna.UI2.WinForms.Guna2DataGridView dgvFornecedores;
        private Guna.UI2.WinForms.Guna2Panel pnlDetalhes;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblNome;
        private Guna.UI2.WinForms.Guna2TextBox txtNome;
        private System.Windows.Forms.Label lblTelefone;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefone;
        private System.Windows.Forms.Label lblNIF;
        private Guna.UI2.WinForms.Guna2TextBox txtNIF;
        private System.Windows.Forms.Label lblEndereco;
        private Guna.UI2.WinForms.Guna2TextBox txtEndereco;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnLimpar;
    }
}
