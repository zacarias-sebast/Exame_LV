namespace exame.Views
{
    partial class Frm_listar_Sessao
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
            dataGridView1 = new DataGridView();
            btnVoltar = new Button();
            btnSair = new Button();
            btnEliminar = new Button();
            btnImprimirPdf = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1251, 382);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnVoltar
            // 
            btnVoltar.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltar.Location = new Point(880, 400);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(129, 48);
            btnVoltar.TabIndex = 7;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.Location = new Point(1137, 400);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(116, 48);
            btnSair.TabIndex = 6;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(1015, 400);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 48);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Excluir";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnImprimirPdf
            // 
            btnImprimirPdf.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImprimirPdf.Location = new Point(659, 400);
            btnImprimirPdf.Name = "btnImprimirPdf";
            btnImprimirPdf.Size = new Size(215, 48);
            btnImprimirPdf.TabIndex = 8;
            btnImprimirPdf.Text = "Exportar PDF";
            btnImprimirPdf.UseVisualStyleBackColor = true;
            btnImprimirPdf.Click += btnImprimirPdf_Click;
            // 
            // Frm_listar_Sessao
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 473);
            Controls.Add(btnImprimirPdf);
            Controls.Add(btnVoltar);
            Controls.Add(btnSair);
            Controls.Add(btnEliminar);
            Controls.Add(dataGridView1);
            Name = "Frm_listar_Sessao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Listar Sessao";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnVoltar;
        private Button btnSair;
        private Button btnEliminar;
        private Button btnImprimirPdf;
    }
}