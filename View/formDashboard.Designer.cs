namespace View
{
    partial class formDashboard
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
            this.lblGrafico = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblValidade = new System.Windows.Forms.Label();
            this.lblUltimas = new System.Windows.Forms.Label();
            this.lblCard1Titulo = new System.Windows.Forms.Label();
            this.lblCard1Valor = new System.Windows.Forms.Label();
            this.lblCard1Detalhe = new System.Windows.Forms.Label();
            this.lblCard2Titulo = new System.Windows.Forms.Label();
            this.lblCard2Valor = new System.Windows.Forms.Label();
            this.lblCard2Detalhe = new System.Windows.Forms.Label();
            this.lblCard3Titulo = new System.Windows.Forms.Label();
            this.lblCard3Valor = new System.Windows.Forms.Label();
            this.lblCard3Detalhe = new System.Windows.Forms.Label();
            this.lblCard4Titulo = new System.Windows.Forms.Label();
            this.lblCard4Valor = new System.Windows.Forms.Label();
            this.lblCard4Detalhe = new System.Windows.Forms.Label();
            this.pnlCard1 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlCard2 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlCard3 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlCard4 = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlGrafico = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvStock = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgvValidade = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgvUltimas = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnAtualizar = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValidade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUltimas)).BeginInit();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.SuspendLayout();
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.Black;
            this.lblTitulo.Location = new System.Drawing.Point(25, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Dashboard";
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(29, 55);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Text = "Resumo da farmácia";
            this.btnAtualizar.BorderRadius = 10;
            this.btnAtualizar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.btnAtualizar.Font = new System.Drawing.Font("Poppins", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White;
            this.btnAtualizar.Location = new System.Drawing.Point(850, 30);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(140, 36);
            this.btnAtualizar.Text = "Actualizar";
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            this.pnlCard1.BorderRadius = 12;
            this.pnlCard1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(156)))), ((int)(((byte)(138)))));
            this.pnlCard1.Location = new System.Drawing.Point(25, 90);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(230, 95);
            this.pnlCard1.Controls.Add(this.lblCard1Titulo);
            this.pnlCard1.Controls.Add(this.lblCard1Valor);
            this.pnlCard1.Controls.Add(this.lblCard1Detalhe);
            this.lblCard1Titulo.AutoSize = true;
            this.lblCard1Titulo.BackColor = System.Drawing.Color.Transparent;
            this.lblCard1Titulo.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblCard1Titulo.ForeColor = System.Drawing.Color.White;
            this.lblCard1Titulo.Location = new System.Drawing.Point(15, 10);
            this.lblCard1Titulo.Name = "lblCard1Titulo";
            this.lblCard1Titulo.Text = "Vendas de hoje";
            this.lblCard1Valor.AutoSize = true;
            this.lblCard1Valor.BackColor = System.Drawing.Color.Transparent;
            this.lblCard1Valor.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard1Valor.ForeColor = System.Drawing.Color.White;
            this.lblCard1Valor.Location = new System.Drawing.Point(13, 30);
            this.lblCard1Valor.Name = "lblCard1Valor";
            this.lblCard1Valor.Text = "-";
            this.lblCard1Detalhe.AutoSize = true;
            this.lblCard1Detalhe.BackColor = System.Drawing.Color.Transparent;
            this.lblCard1Detalhe.Font = new System.Drawing.Font("Poppins", 8F);
            this.lblCard1Detalhe.ForeColor = System.Drawing.Color.White;
            this.lblCard1Detalhe.Location = new System.Drawing.Point(15, 68);
            this.lblCard1Detalhe.Name = "lblCard1Detalhe";
            this.lblCard1Detalhe.Text = "";
            this.pnlCard2.BorderRadius = 12;
            this.pnlCard2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.pnlCard2.Location = new System.Drawing.Point(270, 90);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(230, 95);
            this.pnlCard2.Controls.Add(this.lblCard2Titulo);
            this.pnlCard2.Controls.Add(this.lblCard2Valor);
            this.pnlCard2.Controls.Add(this.lblCard2Detalhe);
            this.lblCard2Titulo.AutoSize = true;
            this.lblCard2Titulo.BackColor = System.Drawing.Color.Transparent;
            this.lblCard2Titulo.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblCard2Titulo.ForeColor = System.Drawing.Color.White;
            this.lblCard2Titulo.Location = new System.Drawing.Point(15, 10);
            this.lblCard2Titulo.Name = "lblCard2Titulo";
            this.lblCard2Titulo.Text = "Faturação do mês";
            this.lblCard2Valor.AutoSize = true;
            this.lblCard2Valor.BackColor = System.Drawing.Color.Transparent;
            this.lblCard2Valor.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard2Valor.ForeColor = System.Drawing.Color.White;
            this.lblCard2Valor.Location = new System.Drawing.Point(13, 30);
            this.lblCard2Valor.Name = "lblCard2Valor";
            this.lblCard2Valor.Text = "-";
            this.lblCard2Detalhe.AutoSize = true;
            this.lblCard2Detalhe.BackColor = System.Drawing.Color.Transparent;
            this.lblCard2Detalhe.Font = new System.Drawing.Font("Poppins", 8F);
            this.lblCard2Detalhe.ForeColor = System.Drawing.Color.White;
            this.lblCard2Detalhe.Location = new System.Drawing.Point(15, 68);
            this.lblCard2Detalhe.Name = "lblCard2Detalhe";
            this.lblCard2Detalhe.Text = "";
            this.pnlCard3.BorderRadius = 12;
            this.pnlCard3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.pnlCard3.Location = new System.Drawing.Point(515, 90);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(230, 95);
            this.pnlCard3.Controls.Add(this.lblCard3Titulo);
            this.pnlCard3.Controls.Add(this.lblCard3Valor);
            this.pnlCard3.Controls.Add(this.lblCard3Detalhe);
            this.lblCard3Titulo.AutoSize = true;
            this.lblCard3Titulo.BackColor = System.Drawing.Color.Transparent;
            this.lblCard3Titulo.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblCard3Titulo.ForeColor = System.Drawing.Color.White;
            this.lblCard3Titulo.Location = new System.Drawing.Point(15, 10);
            this.lblCard3Titulo.Name = "lblCard3Titulo";
            this.lblCard3Titulo.Text = "Stock baixo";
            this.lblCard3Valor.AutoSize = true;
            this.lblCard3Valor.BackColor = System.Drawing.Color.Transparent;
            this.lblCard3Valor.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard3Valor.ForeColor = System.Drawing.Color.White;
            this.lblCard3Valor.Location = new System.Drawing.Point(13, 30);
            this.lblCard3Valor.Name = "lblCard3Valor";
            this.lblCard3Valor.Text = "-";
            this.lblCard3Detalhe.AutoSize = true;
            this.lblCard3Detalhe.BackColor = System.Drawing.Color.Transparent;
            this.lblCard3Detalhe.Font = new System.Drawing.Font("Poppins", 8F);
            this.lblCard3Detalhe.ForeColor = System.Drawing.Color.White;
            this.lblCard3Detalhe.Location = new System.Drawing.Point(15, 68);
            this.lblCard3Detalhe.Name = "lblCard3Detalhe";
            this.lblCard3Detalhe.Text = "";
            this.pnlCard4.BorderRadius = 12;
            this.pnlCard4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlCard4.Location = new System.Drawing.Point(760, 90);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(230, 95);
            this.pnlCard4.Controls.Add(this.lblCard4Titulo);
            this.pnlCard4.Controls.Add(this.lblCard4Valor);
            this.pnlCard4.Controls.Add(this.lblCard4Detalhe);
            this.lblCard4Titulo.AutoSize = true;
            this.lblCard4Titulo.BackColor = System.Drawing.Color.Transparent;
            this.lblCard4Titulo.Font = new System.Drawing.Font("Poppins SemiBold", 9F);
            this.lblCard4Titulo.ForeColor = System.Drawing.Color.White;
            this.lblCard4Titulo.Location = new System.Drawing.Point(15, 10);
            this.lblCard4Titulo.Name = "lblCard4Titulo";
            this.lblCard4Titulo.Text = "Validade";
            this.lblCard4Valor.AutoSize = true;
            this.lblCard4Valor.BackColor = System.Drawing.Color.Transparent;
            this.lblCard4Valor.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.lblCard4Valor.ForeColor = System.Drawing.Color.White;
            this.lblCard4Valor.Location = new System.Drawing.Point(13, 30);
            this.lblCard4Valor.Name = "lblCard4Valor";
            this.lblCard4Valor.Text = "-";
            this.lblCard4Detalhe.AutoSize = true;
            this.lblCard4Detalhe.BackColor = System.Drawing.Color.Transparent;
            this.lblCard4Detalhe.Font = new System.Drawing.Font("Poppins", 8F);
            this.lblCard4Detalhe.ForeColor = System.Drawing.Color.White;
            this.lblCard4Detalhe.Location = new System.Drawing.Point(15, 68);
            this.lblCard4Detalhe.Name = "lblCard4Detalhe";
            this.lblCard4Detalhe.Text = "";
            this.lblGrafico.AutoSize = true;
            this.lblGrafico.BackColor = System.Drawing.Color.Transparent;
            this.lblGrafico.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.lblGrafico.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblGrafico.Location = new System.Drawing.Point(25, 198);
            this.lblGrafico.Name = "lblGrafico";
            this.lblGrafico.Text = "Faturação dos últimos 7 dias";
            this.lblStock.AutoSize = true;
            this.lblStock.BackColor = System.Drawing.Color.Transparent;
            this.lblStock.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblStock.Location = new System.Drawing.Point(520, 198);
            this.lblStock.Name = "lblStock";
            this.lblStock.Text = "Alertas de stock";
            this.lblValidade.AutoSize = true;
            this.lblValidade.BackColor = System.Drawing.Color.Transparent;
            this.lblValidade.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.lblValidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblValidade.Location = new System.Drawing.Point(25, 428);
            this.lblValidade.Name = "lblValidade";
            this.lblValidade.Text = "Validade (próximos 60 dias)";
            this.lblUltimas.AutoSize = true;
            this.lblUltimas.BackColor = System.Drawing.Color.Transparent;
            this.lblUltimas.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.lblUltimas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblUltimas.Location = new System.Drawing.Point(520, 428);
            this.lblUltimas.Name = "lblUltimas";
            this.lblUltimas.Text = "Últimas vendas";
            this.pnlGrafico.BorderRadius = 10;
            this.pnlGrafico.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.pnlGrafico.Location = new System.Drawing.Point(25, 225);
            this.pnlGrafico.Name = "pnlGrafico";
            this.pnlGrafico.Padding = new System.Windows.Forms.Padding(5);
            this.pnlGrafico.Size = new System.Drawing.Size(480, 195);
            this.dgvStock.Location = new System.Drawing.Point(520, 225);
            this.dgvStock.Name = "dgvStock";
            this.dgvStock.Size = new System.Drawing.Size(470, 195);
            this.dgvStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvValidade.Location = new System.Drawing.Point(25, 455);
            this.dgvValidade.Name = "dgvValidade";
            this.dgvValidade.Size = new System.Drawing.Size(480, 180);
            this.dgvValidade.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dgvUltimas.Location = new System.Drawing.Point(520, 455);
            this.dgvUltimas.Name = "dgvUltimas";
            this.dgvUltimas.Size = new System.Drawing.Size(470, 180);
            this.dgvUltimas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1017, 655);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.btnAtualizar);
            this.Controls.Add(this.pnlCard1);
            this.Controls.Add(this.pnlCard2);
            this.Controls.Add(this.pnlCard3);
            this.Controls.Add(this.pnlCard4);
            this.Controls.Add(this.lblGrafico);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblValidade);
            this.Controls.Add(this.lblUltimas);
            this.Controls.Add(this.pnlGrafico);
            this.Controls.Add(this.dgvStock);
            this.Controls.Add(this.dgvValidade);
            this.Controls.Add(this.dgvUltimas);
            this.Name = "formDashboard";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.formDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValidade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUltimas)).EndInit();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblGrafico;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblValidade;
        private System.Windows.Forms.Label lblUltimas;
        private System.Windows.Forms.Label lblCard1Titulo;
        private System.Windows.Forms.Label lblCard1Valor;
        private System.Windows.Forms.Label lblCard1Detalhe;
        private System.Windows.Forms.Label lblCard2Titulo;
        private System.Windows.Forms.Label lblCard2Valor;
        private System.Windows.Forms.Label lblCard2Detalhe;
        private System.Windows.Forms.Label lblCard3Titulo;
        private System.Windows.Forms.Label lblCard3Valor;
        private System.Windows.Forms.Label lblCard3Detalhe;
        private System.Windows.Forms.Label lblCard4Titulo;
        private System.Windows.Forms.Label lblCard4Valor;
        private System.Windows.Forms.Label lblCard4Detalhe;
        private Guna.UI2.WinForms.Guna2Panel pnlCard1;
        private Guna.UI2.WinForms.Guna2Panel pnlCard2;
        private Guna.UI2.WinForms.Guna2Panel pnlCard3;
        private Guna.UI2.WinForms.Guna2Panel pnlCard4;
        private Guna.UI2.WinForms.Guna2Panel pnlGrafico;
        private Guna.UI2.WinForms.Guna2DataGridView dgvStock;
        private Guna.UI2.WinForms.Guna2DataGridView dgvValidade;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUltimas;
        private Guna.UI2.WinForms.Guna2Button btnAtualizar;
    }
}
