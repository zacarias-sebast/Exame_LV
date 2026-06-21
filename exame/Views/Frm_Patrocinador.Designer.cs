namespace exame.Views
{
    partial class Frm_Patrocinador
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
            label4 = new Label();
            btnSair = new Button();
            btnLimpar = new Button();
            btnGuardar = new Button();
            txtValorPatrocinio = new TextBox();
            txtNome = new TextBox();
            lbnfo = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            richTextBox1 = new RichTextBox();
            lblinfo = new Label();
            button2 = new Button();
            button1 = new Button();
            btnEliminar = new Button();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Algerian", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(219, 20);
            label4.Name = "label4";
            label4.Size = new Size(188, 25);
            label4.TabIndex = 21;
            label4.Text = "Partrocinador";
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.Location = new Point(378, 254);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(180, 47);
            btnSair.TabIndex = 20;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(202, 254);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(170, 47);
            btnLimpar.TabIndex = 19;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(26, 254);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(170, 47);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtValorPatrocinio
            // 
            txtValorPatrocinio.Location = new Point(219, 120);
            txtValorPatrocinio.Name = "txtValorPatrocinio";
            txtValorPatrocinio.Size = new Size(339, 31);
            txtValorPatrocinio.TabIndex = 16;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(135, 69);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(423, 31);
            txtNome.TabIndex = 15;
            // 
            // lbnfo
            // 
            lbnfo.AutoSize = true;
            lbnfo.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbnfo.Location = new Point(26, 304);
            lbnfo.Name = "lbnfo";
            lbnfo.Size = new Size(22, 32);
            lbnfo.TabIndex = 14;
            lbnfo.Text = ".";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 184);
            label3.Name = "label3";
            label3.Size = new Size(142, 32);
            label3.TabIndex = 13;
            label3.Text = " Beneficios";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 120);
            label2.Name = "label2";
            label2.Size = new Size(203, 32);
            label2.TabIndex = 12;
            label2.Text = " ValorPatrocinio";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 66);
            label1.Name = "label1";
            label1.Size = new Size(84, 32);
            label1.TabIndex = 11;
            label1.Text = "Nome";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(219, 168);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(339, 72);
            richTextBox1.TabIndex = 22;
            richTextBox1.Text = "";
            // 
            // lblinfo
            // 
            lblinfo.AutoSize = true;
            lblinfo.Location = new Point(573, 333);
            lblinfo.Name = "lblinfo";
            lblinfo.Size = new Size(20, 25);
            lblinfo.TabIndex = 27;
            lblinfo.Text = "..";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(703, 297);
            button2.Name = "button2";
            button2.Size = new Size(129, 48);
            button2.TabIndex = 26;
            button2.Text = "Adicionar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(960, 297);
            button1.Name = "button1";
            button1.Size = new Size(116, 48);
            button1.TabIndex = 25;
            button1.Text = "Sair";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(838, 297);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(116, 48);
            btnEliminar.TabIndex = 24;
            btnEliminar.Text = "Excluir";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(573, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(504, 225);
            dataGridView1.TabIndex = 23;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Algerian", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(573, 20);
            label5.Name = "label5";
            label5.Size = new Size(320, 25);
            label5.TabIndex = 28;
            label5.Text = "Listagem de Patrocinaror";
            // 
            // Frm_Patrocinador
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 376);
            Controls.Add(label5);
            Controls.Add(lblinfo);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnEliminar);
            Controls.Add(dataGridView1);
            Controls.Add(richTextBox1);
            Controls.Add(label4);
            Controls.Add(btnSair);
            Controls.Add(btnLimpar);
            Controls.Add(btnGuardar);
            Controls.Add(txtValorPatrocinio);
            Controls.Add(txtNome);
            Controls.Add(lbnfo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frm_Patrocinador";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patrocinador";
            Load += Frm_Patrocinador_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Button btnSair;
        private Button btnLimpar;
        private Button btnGuardar;
        private TextBox txtValorPatrocinio;
        private TextBox txtNome;
        private Label lbnfo;
        private Label label3;
        private Label label2;
        private Label label1;
        private RichTextBox richTextBox1;
        private Label lblinfo;
        private Button button2;
        private Button button1;
        private Button btnEliminar;
        private DataGridView dataGridView1;
        private Label label5;
    }
}