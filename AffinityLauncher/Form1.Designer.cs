namespace AffinityLauncher
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.flpCores = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.pnlAfinidade = new System.Windows.Forms.Panel();
            this.pageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
            this.label2 = new System.Windows.Forms.Label();
            this.btnInstalar = new System.Windows.Forms.Button();
            this.btnRemover = new System.Windows.Forms.Button();
            this.pnlGerenciamento = new System.Windows.Forms.Panel();
            this.pnlAfinidade.SuspendLayout();
            this.pnlGerenciamento.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(274, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selecione os núcleos de CPU para o aplicativo";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // flpCores
            // 
            this.flpCores.Location = new System.Drawing.Point(33, 25);
            this.flpCores.Name = "flpCores";
            this.flpCores.Size = new System.Drawing.Size(271, 243);
            this.flpCores.TabIndex = 1;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(229, 274);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(33, 274);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(75, 23);
            this.btnIniciar.TabIndex = 4;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // pnlAfinidade
            // 
            this.pnlAfinidade.Controls.Add(this.label1);
            this.pnlAfinidade.Controls.Add(this.btnIniciar);
            this.pnlAfinidade.Controls.Add(this.flpCores);
            this.pnlAfinidade.Controls.Add(this.btnCancelar);
            this.pnlAfinidade.Location = new System.Drawing.Point(12, 12);
            this.pnlAfinidade.Name = "pnlAfinidade";
            this.pnlAfinidade.Size = new System.Drawing.Size(377, 315);
            this.pnlAfinidade.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(346, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Gerenciar integração com o menu de contexto do Windows.";
            // 
            // btnInstalar
            // 
            this.btnInstalar.Location = new System.Drawing.Point(6, 155);
            this.btnInstalar.Name = "btnInstalar";
            this.btnInstalar.Size = new System.Drawing.Size(150, 23);
            this.btnInstalar.TabIndex = 6;
            this.btnInstalar.Text = "Instalar Menu de Contexto";
            this.btnInstalar.UseVisualStyleBackColor = true;
            this.btnInstalar.Click += new System.EventHandler(this.btnInstalar_Click);
            // 
            // btnRemover
            // 
            this.btnRemover.Location = new System.Drawing.Point(192, 155);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(157, 23);
            this.btnRemover.TabIndex = 7;
            this.btnRemover.Text = "Remover Menu de Contexto";
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // pnlGerenciamento
            // 
            this.pnlGerenciamento.Controls.Add(this.label2);
            this.pnlGerenciamento.Controls.Add(this.btnRemover);
            this.pnlGerenciamento.Controls.Add(this.btnInstalar);
            this.pnlGerenciamento.Location = new System.Drawing.Point(456, 12);
            this.pnlGerenciamento.Name = "pnlGerenciamento";
            this.pnlGerenciamento.Size = new System.Drawing.Size(363, 315);
            this.pnlGerenciamento.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(874, 344);
            this.Controls.Add(this.pnlGerenciamento);
            this.Controls.Add(this.pnlAfinidade);
            this.Name = "Form1";
            this.Text = "AffinityLauncher";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlAfinidade.ResumeLayout(false);
            this.pnlAfinidade.PerformLayout();
            this.pnlGerenciamento.ResumeLayout(false);
            this.pnlGerenciamento.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flpCores;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Panel pnlAfinidade;
        private System.Windows.Forms.PageSetupDialog pageSetupDialog1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Button btnInstalar;
        private System.Windows.Forms.Panel pnlGerenciamento;
    }
}

