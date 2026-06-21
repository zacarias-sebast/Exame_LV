namespace exame.Views
{
    partial class Frm_listar_bilhte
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
            btnNovaSessao = new Button();
            btnNovo = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dataGridView1 = new DataGridView();
            btnImprimirPdf = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnNovaSessao
            // 
            btnNovaSessao.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNovaSessao.Location = new Point(1273, 381);
            btnNovaSessao.Name = "btnNovaSessao";
            btnNovaSessao.Size = new Size(177, 48);
            btnNovaSessao.TabIndex = 10;
            btnNovaSessao.Text = "Nova Sessão";
            btnNovaSessao.UseVisualStyleBackColor = true;
            btnNovaSessao.Click += btnNovaSessao_Click;
            // 
            // btnNovo
            // 
            btnNovo.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNovo.Location = new Point(805, 381);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(176, 48);
            btnNovo.TabIndex = 9;
            btnNovo.Text = "Novo Bilhete";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(1120, 381);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(147, 48);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "alterar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(996, 381);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(118, 48);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1438, 348);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnImprimirPdf
            // 
            btnImprimirPdf.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImprimirPdf.Location = new Point(570, 381);
            btnImprimirPdf.Name = "btnImprimirPdf";
            btnImprimirPdf.Size = new Size(215, 48);
            btnImprimirPdf.TabIndex = 12;
            btnImprimirPdf.Text = "Exportar PDF";
            btnImprimirPdf.UseVisualStyleBackColor = true;
            btnImprimirPdf.Click += btnImprimirPdf_Click;
            // 
            // Frm_listar_bilhte
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1461, 450);
            Controls.Add(btnImprimirPdf);
            Controls.Add(dataGridView1);
            Controls.Add(btnNovaSessao);
            Controls.Add(btnNovo);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Name = "Frm_listar_bilhte";
            Text = "Frm_listar_bilhte";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnNovaSessao;
        private Button btnNovo;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dataGridView1;
        private Button btnImprimirPdf;
    }
}