namespace exame.Views
{
    partial class Frm_Participante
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lbnfo = new Label();
            txtNome = new TextBox();
            txtEmail = new TextBox();
            txtTelefone = new TextBox();
            btnGuardar = new Button();
            btnLimpar = new Button();
            btnSair = new Button();
            label4 = new Label();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnActualizar = new Button();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 67);
            label1.Name = "label1";
            label1.Size = new Size(84, 32);
            label1.TabIndex = 0;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 118);
            label2.Name = "label2";
            label2.Size = new Size(77, 32);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 166);
            label3.Name = "label3";
            label3.Size = new Size(115, 32);
            label3.TabIndex = 2;
            label3.Text = "Telefone";
            // 
            // lbnfo
            // 
            lbnfo.AutoSize = true;
            lbnfo.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbnfo.Location = new Point(12, 269);
            lbnfo.Name = "lbnfo";
            lbnfo.Size = new Size(22, 32);
            lbnfo.TabIndex = 3;
            lbnfo.Text = ".";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(121, 70);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(408, 31);
            txtNome.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(121, 118);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(408, 31);
            txtEmail.TabIndex = 5;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(147, 166);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(382, 31);
            txtTelefone.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(12, 224);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(170, 47);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(188, 224);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(170, 47);
            btnLimpar.TabIndex = 8;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.Location = new Point(364, 224);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(170, 47);
            btnSair.TabIndex = 9;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Algerian", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(205, 21);
            label4.Name = "label4";
            label4.Size = new Size(166, 25);
            label4.TabIndex = 10;
            label4.Text = "Participante";
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(853, 274);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(104, 42);
            btnEliminar.TabIndex = 36;
            btnEliminar.Text = "Excluir";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(963, 274);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 42);
            btnCancelar.TabIndex = 35;
            btnCancelar.Text = "Sair";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(698, 274);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(136, 42);
            btnActualizar.TabIndex = 34;
            btnActualizar.Text = "Alterar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(540, 70);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(517, 192);
            dataGridView1.TabIndex = 32;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Algerian", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(540, 21);
            label5.Name = "label5";
            label5.Size = new Size(311, 25);
            label5.TabIndex = 37;
            label5.Text = "Listagem de Participante";
            // 
            // Frm_Participante
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1065, 328);
            Controls.Add(label5);
            Controls.Add(btnEliminar);
            Controls.Add(btnCancelar);
            Controls.Add(btnActualizar);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(btnSair);
            Controls.Add(btnLimpar);
            Controls.Add(btnGuardar);
            Controls.Add(txtTelefone);
            Controls.Add(txtEmail);
            Controls.Add(txtNome);
            Controls.Add(lbnfo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frm_Participante";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Participante";
            Load += Frm_Participante_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label lbnfo;
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txtTelefone;
        private Button btnGuardar;
        private Button btnLimpar;
        private Button btnSair;
        private Label label4;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnActualizar;
        private DataGridView dataGridView1;
        private Label label5;
    }
}