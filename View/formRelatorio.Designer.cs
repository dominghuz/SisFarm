namespace View
{
    partial class formRelatorio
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblDe = new System.Windows.Forms.Label();
            this.lblAte = new System.Windows.Forms.Label();
            this.lblResumo = new System.Windows.Forms.Label();
            this.lblDica = new System.Windows.Forms.Label();
            this.cbTipo = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpDe = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpAte = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnGerar = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportar = new Guna.UI2.WinForms.Guna2Button();
            this.dgvRelatorio = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(25, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Relatórios";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Analise as vendas e o stock";
            //
            // lblTipo
            //
            this.lblTipo.AutoSize = true;
            this.lblTipo.BackColor = System.Drawing.Color.Transparent;
            this.lblTipo.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblTipo.Location = new System.Drawing.Point(27, 75);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Text = "Relatório";
            //
            // lblDe
            //
            this.lblDe.AutoSize = true;
            this.lblDe.BackColor = System.Drawing.Color.Transparent;
            this.lblDe.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblDe.Location = new System.Drawing.Point(292, 75);
            this.lblDe.Name = "lblDe";
            this.lblDe.Text = "De";
            //
            // lblAte
            //
            this.lblAte.AutoSize = true;
            this.lblAte.BackColor = System.Drawing.Color.Transparent;
            this.lblAte.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblAte.Location = new System.Drawing.Point(487, 75);
            this.lblAte.Name = "lblAte";
            this.lblAte.Text = "Até";
            //
            // cbTipo
            //
            this.cbTipo.BackColor = System.Drawing.Color.Transparent;
            this.cbTipo.BorderRadius = 10;
            this.cbTipo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTipo.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.cbTipo.Font = new System.Drawing.Font("Poppins", 9F);
            this.cbTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cbTipo.ItemHeight = 30;
            this.cbTipo.Location = new System.Drawing.Point(25, 95);
            this.cbTipo.Name = "cbTipo";
            this.cbTipo.Size = new System.Drawing.Size(250, 36);
            this.cbTipo.TabIndex = 0;
            this.cbTipo.SelectedIndexChanged += new System.EventHandler(this.cbTipo_SelectedIndexChanged);
            //
            // dtpDe
            //
            this.dtpDe.BorderRadius = 10;
            this.dtpDe.Checked = true;
            this.dtpDe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.dtpDe.Font = new System.Drawing.Font("Poppins", 9F);
            this.dtpDe.ForeColor = System.Drawing.Color.White;
            this.dtpDe.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDe.Location = new System.Drawing.Point(290, 95);
            this.dtpDe.Name = "dtpDe";
            this.dtpDe.Size = new System.Drawing.Size(180, 36);
            this.dtpDe.TabIndex = 1;
            //
            // dtpAte
            //
            this.dtpAte.BorderRadius = 10;
            this.dtpAte.Checked = true;
            this.dtpAte.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.dtpAte.Font = new System.Drawing.Font("Poppins", 9F);
            this.dtpAte.ForeColor = System.Drawing.Color.White;
            this.dtpAte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAte.Location = new System.Drawing.Point(485, 95);
            this.dtpAte.Name = "dtpAte";
            this.dtpAte.Size = new System.Drawing.Size(180, 36);
            this.dtpAte.TabIndex = 2;
            //
            // btnGerar
            //
            this.btnGerar.BorderRadius = 10;
            this.btnGerar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.btnGerar.Font = new System.Drawing.Font("Poppins", 9F, System.Drawing.FontStyle.Bold);
            this.btnGerar.ForeColor = System.Drawing.Color.White;
            this.btnGerar.Location = new System.Drawing.Point(680, 95);
            this.btnGerar.Name = "btnGerar";
            this.btnGerar.Size = new System.Drawing.Size(140, 36);
            this.btnGerar.TabIndex = 3;
            this.btnGerar.Text = "Gerar";
            this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
            //
            // btnExportar
            //
            this.btnExportar.BorderRadius = 10;
            this.btnExportar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(227)))), ((int)(((byte)(215)))));
            this.btnExportar.Font = new System.Drawing.Font("Poppins", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnExportar.Location = new System.Drawing.Point(835, 95);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(155, 36);
            this.btnExportar.TabIndex = 4;
            this.btnExportar.Text = "Exportar CSV";
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            //
            // dgvRelatorio
            //
            this.dgvRelatorio.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRelatorio.Location = new System.Drawing.Point(25, 150);
            this.dgvRelatorio.Name = "dgvRelatorio";
            this.dgvRelatorio.Size = new System.Drawing.Size(965, 430);
            this.dgvRelatorio.TabIndex = 5;
            this.dgvRelatorio.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRelatorio_CellDoubleClick);
            //
            // lblResumo
            //
            this.lblResumo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblResumo.AutoSize = true;
            this.lblResumo.BackColor = System.Drawing.Color.Transparent;
            this.lblResumo.Font = new System.Drawing.Font("Poppins", 12F, System.Drawing.FontStyle.Bold);
            this.lblResumo.Location = new System.Drawing.Point(25, 592);
            this.lblResumo.Name = "lblResumo";
            this.lblResumo.Text = "";
            //
            // lblDica
            //
            this.lblDica.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDica.BackColor = System.Drawing.Color.Transparent;
            this.lblDica.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblDica.ForeColor = System.Drawing.Color.Gray;
            this.lblDica.Location = new System.Drawing.Point(560, 598);
            this.lblDica.Name = "lblDica";
            this.lblDica.Size = new System.Drawing.Size(430, 22);
            this.lblDica.Text = "";
            this.lblDica.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // formRelatorio
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1017, 655);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.lblDe);
            this.Controls.Add(this.lblAte);
            this.Controls.Add(this.cbTipo);
            this.Controls.Add(this.dtpDe);
            this.Controls.Add(this.dtpAte);
            this.Controls.Add(this.btnGerar);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.dgvRelatorio);
            this.Controls.Add(this.lblResumo);
            this.Controls.Add(this.lblDica);
            this.Name = "formRelatorio";
            this.Text = "Relatórios";
            this.Load += new System.EventHandler(this.formRelatorio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblDe;
        private System.Windows.Forms.Label lblAte;
        private System.Windows.Forms.Label lblResumo;
        private System.Windows.Forms.Label lblDica;
        private Guna.UI2.WinForms.Guna2ComboBox cbTipo;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDe;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpAte;
        private Guna.UI2.WinForms.Guna2Button btnGerar;
        private Guna.UI2.WinForms.Guna2Button btnExportar;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRelatorio;
    }
}
