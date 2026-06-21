namespace exame.Views
{
    partial class Frm_Orador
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
            txtEmail = new TextBox();
            txtNomeOrador = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtTelefone = new TextBox();
            label3 = new Label();
            cbtxEspecialidade = new ComboBox();
            label4 = new Label();
            btnGuardar = new Button();
            btnLimpar = new Button();
            btnCancelar = new Button();
            lbInf = new Label();
            groupBox1 = new GroupBox();
            label5 = new Label();
            btnEliminar = new Button();
            LbInfo = new Label();
            button1 = new Button();
            btnActualizar = new Button();
            btnAdicionar = new Button();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(111, 150);
            txtEmail.MaxLength = 40;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "grupo15@gmail.com";
            txtEmail.Size = new Size(394, 31);
            txtEmail.TabIndex = 9;
            // 
            // txtNomeOrador
            // 
            txtNomeOrador.Location = new Point(90, 39);
            txtNomeOrador.Name = "txtNomeOrador";
            txtNomeOrador.PlaceholderText = "Manuel Joaquim";
            txtNomeOrador.Size = new Size(415, 31);
            txtNomeOrador.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 145);
            label2.Name = "label2";
            label2.Size = new Size(77, 32);
            label2.TabIndex = 7;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 38);
            label1.Name = "label1";
            label1.Size = new Size(84, 32);
            label1.TabIndex = 6;
            label1.Text = "Nome";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(135, 93);
            txtTelefone.MaxLength = 13;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.PlaceholderText = "+244 925906543";
            txtTelefone.Size = new Size(370, 31);
            txtTelefone.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 93);
            label3.Name = "label3";
            label3.Size = new Size(115, 32);
            label3.TabIndex = 11;
            label3.Text = "Telefone";
            // 
            // cbtxEspecialidade
            // 
            cbtxEspecialidade.FormattingEnabled = true;
            cbtxEspecialidade.Items.AddRange(new object[] { "Comunicação e expressão Oral", "Educação e formação", "Liderança e motivação", "Outros" });
            cbtxEspecialidade.Location = new Point(201, 208);
            cbtxEspecialidade.Name = "cbtxEspecialidade";
            cbtxEspecialidade.Size = new Size(304, 32);
            cbtxEspecialidade.TabIndex = 20;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(17, 203);
            label4.Name = "label4";
            label4.Size = new Size(169, 32);
            label4.TabIndex = 21;
            label4.Text = "Especialidade";
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(6, 275);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(162, 42);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(189, 275);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(162, 42);
            btnLimpar.TabIndex = 23;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(375, 275);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(130, 42);
            btnCancelar.TabIndex = 24;
            btnCancelar.Text = "Sair";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lbInf
            // 
            lbInf.AutoSize = true;
            lbInf.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbInf.Location = new Point(17, 321);
            lbInf.Name = "lbInf";
            lbInf.Size = new Size(22, 32);
            lbInf.TabIndex = 25;
            lbInf.Text = ".";
            lbInf.Click += lbInf_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnEliminar);
            groupBox1.Controls.Add(LbInfo);
            groupBox1.Controls.Add(txtNomeOrador);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(lbInf);
            groupBox1.Controls.Add(btnActualizar);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnAdicionar);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(txtTelefone);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cbtxEspecialidade);
            groupBox1.Font = new Font("Stencil", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(1, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1179, 375);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            groupBox1.Text = "Novo Orador";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(521, 27);
            label5.Name = "label5";
            label5.Size = new Size(282, 32);
            label5.TabIndex = 34;
            label5.Text = "Listagem dos Oradores";
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(905, 311);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(115, 42);
            btnEliminar.TabIndex = 33;
            btnEliminar.Text = "Excluir";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // LbInfo
            // 
            LbInfo.AutoSize = true;
            LbInfo.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            LbInfo.Location = new Point(544, 347);
            LbInfo.Name = "LbInfo";
            LbInfo.Size = new Size(16, 25);
            LbInfo.TabIndex = 32;
            LbInfo.Text = ".";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(1026, 311);
            button1.Name = "button1";
            button1.Size = new Size(139, 42);
            button1.TabIndex = 31;
            button1.Text = "Sair";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(777, 311);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(111, 42);
            btnActualizar.TabIndex = 30;
            btnActualizar.Text = "Alterar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.Location = new Point(594, 311);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(162, 42);
            btnAdicionar.TabIndex = 29;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(521, 67);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(644, 225);
            dataGridView1.TabIndex = 28;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Frm_Orador
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 388);
            Controls.Add(groupBox1);
            Name = "Frm_Orador";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frm_Orador";
            Load += Frm_Orador_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtEmail;
        private TextBox txtNomeOrador;
        private Label label2;
        private Label label1;
        private TextBox txtTelefone;
        private Label label3;
        private ComboBox cbtxEspecialidade;
        private Label label4;
        private Button btnGuardar;
        private Button btnLimpar;
        private Button btnCancelar;
        private Label lbInf;
        private GroupBox groupBox1;
        private Button btnEliminar;
        private Button button1;
        private Button btnActualizar;
        private Button btnAdicionar;
        private DataGridView dataGridView1;
        private Label LbInfo;
        private Label label5;
    }
}