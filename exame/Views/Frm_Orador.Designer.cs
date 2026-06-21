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
            splitContainer1 = new SplitContainer();
            pnlDireito = new Panel();
            label5 = new Label();
            pnlBotoesDir = new FlowLayoutPanel();
            button1 = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            LbInfo = new Label();
            dataGridView1 = new DataGridView();
            pnlEsquerdo = new Panel();
            pnlBotoesEsq = new FlowLayoutPanel();
            btnCancelar = new Button();
            btnLimpar = new Button();
            btnGuardar = new Button();
            cbtxEspecialidade = new ComboBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label2 = new Label();
            txtTelefone = new TextBox();
            label3 = new Label();
            txtNomeOrador = new TextBox();
            label1 = new Label();
            lbInf = new Label();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            pnlDireito.SuspendLayout();
            pnlBotoesDir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlEsquerdo.SuspendLayout();
            pnlBotoesEsq.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(3, 27);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(pnlEsquerdo);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            splitContainer1.Panel1MinSize = 360;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(pnlDireito);
            splitContainer1.Panel2MinSize = 380;
            splitContainer1.Size = new Size(1705, 374);
            splitContainer1.SplitterDistance = 815;
            splitContainer1.TabIndex = 0;
            // 
            // pnlDireito
            // 
            pnlDireito.Controls.Add(dataGridView1);
            pnlDireito.Controls.Add(LbInfo);
            pnlDireito.Controls.Add(pnlBotoesDir);
            pnlDireito.Controls.Add(label5);
            pnlDireito.Location = new Point(12, 3);
            pnlDireito.Name = "pnlDireito";
            pnlDireito.Padding = new Padding(10, 8, 12, 8);
            pnlDireito.Size = new Size(874, 371);
            pnlDireito.TabIndex = 0;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(10, 8);
            label5.Name = "label5";
            label5.Size = new Size(852, 36);
            label5.TabIndex = 34;
            label5.Text = "Listagem dos Oradores";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBotoesDir
            // 
            pnlBotoesDir.Controls.Add(btnActualizar);
            pnlBotoesDir.Controls.Add(btnEliminar);
            pnlBotoesDir.Controls.Add(button1);
            pnlBotoesDir.Dock = DockStyle.Bottom;
            pnlBotoesDir.Location = new Point(10, 307);
            pnlBotoesDir.Name = "pnlBotoesDir";
            pnlBotoesDir.Padding = new Padding(0, 7, 0, 0);
            pnlBotoesDir.Size = new Size(852, 56);
            pnlBotoesDir.TabIndex = 33;
            pnlBotoesDir.WrapContents = false;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(259, 10);
            button1.Name = "button1";
            button1.Size = new Size(110, 42);
            button1.TabIndex = 31;
            button1.Text = "Sair";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(128, 7);
            btnEliminar.Margin = new Padding(0, 0, 8, 0);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 42);
            btnEliminar.TabIndex = 33;
            btnEliminar.Text = "Excluir";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(0, 7);
            btnActualizar.Margin = new Padding(0, 0, 8, 0);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(120, 42);
            btnActualizar.TabIndex = 30;
            btnActualizar.Text = "Alterar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // LbInfo
            // 
            LbInfo.Dock = DockStyle.Bottom;
            LbInfo.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            LbInfo.ForeColor = Color.DimGray;
            LbInfo.Location = new Point(10, 281);
            LbInfo.Name = "LbInfo";
            LbInfo.Size = new Size(852, 26);
            LbInfo.TabIndex = 32;
            LbInfo.Text = ".";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(10, 44);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 40;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(852, 237);
            dataGridView1.TabIndex = 28;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // pnlEsquerdo
            // 
            pnlEsquerdo.Controls.Add(lbInf);
            pnlEsquerdo.Controls.Add(label1);
            pnlEsquerdo.Controls.Add(txtNomeOrador);
            pnlEsquerdo.Controls.Add(label3);
            pnlEsquerdo.Controls.Add(txtTelefone);
            pnlEsquerdo.Controls.Add(label2);
            pnlEsquerdo.Controls.Add(txtEmail);
            pnlEsquerdo.Controls.Add(label4);
            pnlEsquerdo.Controls.Add(cbtxEspecialidade);
            pnlEsquerdo.Controls.Add(pnlBotoesEsq);
            pnlEsquerdo.Location = new Point(0, -15);
            pnlEsquerdo.Name = "pnlEsquerdo";
            pnlEsquerdo.Padding = new Padding(12, 8, 12, 8);
            pnlEsquerdo.Size = new Size(640, 389);
            pnlEsquerdo.TabIndex = 0;
            // 
            // pnlBotoesEsq
            // 
            pnlBotoesEsq.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBotoesEsq.Controls.Add(btnGuardar);
            pnlBotoesEsq.Controls.Add(btnLimpar);
            pnlBotoesEsq.Controls.Add(btnCancelar);
            pnlBotoesEsq.Location = new Point(12, 220);
            pnlBotoesEsq.Name = "pnlBotoesEsq";
            pnlBotoesEsq.Size = new Size(567, 48);
            pnlBotoesEsq.TabIndex = 22;
            pnlBotoesEsq.WrapContents = false;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(313, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 42);
            btnCancelar.TabIndex = 24;
            btnCancelar.Text = "Sair";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(155, 0);
            btnLimpar.Margin = new Padding(0, 0, 10, 0);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(145, 42);
            btnLimpar.TabIndex = 23;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(0, 0);
            btnGuardar.Margin = new Padding(0, 0, 10, 0);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(145, 42);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cbtxEspecialidade
            // 
            cbtxEspecialidade.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbtxEspecialidade.DropDownStyle = ComboBoxStyle.DropDownList;
            cbtxEspecialidade.FormattingEnabled = true;
            cbtxEspecialidade.Items.AddRange(new object[] { "Comunicação e expressão Oral", "Educação e formação", "Liderança e motivação", "Outros" });
            cbtxEspecialidade.Location = new Point(175, 166);
            cbtxEspecialidade.Name = "cbtxEspecialidade";
            cbtxEspecialidade.Size = new Size(444, 32);
            cbtxEspecialidade.TabIndex = 20;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 168);
            label4.Name = "label4";
            label4.Size = new Size(169, 32);
            label4.TabIndex = 21;
            label4.Text = "Especialidade";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(130, 116);
            txtEmail.MaxLength = 40;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "grupo15@gmail.com";
            txtEmail.Size = new Size(489, 31);
            txtEmail.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 118);
            label2.Name = "label2";
            label2.Size = new Size(77, 32);
            label2.TabIndex = 7;
            label2.Text = "Email";
            // 
            // txtTelefone
            // 
            txtTelefone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTelefone.Location = new Point(130, 66);
            txtTelefone.MaxLength = 13;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.PlaceholderText = "+244 925906543";
            txtTelefone.Size = new Size(489, 31);
            txtTelefone.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 68);
            label3.Name = "label3";
            label3.Size = new Size(115, 32);
            label3.TabIndex = 11;
            label3.Text = "Telefone";
            // 
            // txtNomeOrador
            // 
            txtNomeOrador.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNomeOrador.Location = new Point(130, 16);
            txtNomeOrador.Name = "txtNomeOrador";
            txtNomeOrador.PlaceholderText = "Manuel Joaquim";
            txtNomeOrador.Size = new Size(489, 31);
            txtNomeOrador.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(84, 32);
            label1.TabIndex = 6;
            label1.Text = "Nome";
            // 
            // lbInf
            // 
            lbInf.AutoSize = true;
            lbInf.Location = new Point(15, 333);
            lbInf.Name = "lbInf";
            lbInf.Size = new Size(17, 24);
            lbInf.TabIndex = 23;
            lbInf.Text = ".";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(splitContainer1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Stencil", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1711, 404);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            groupBox1.Text = "Novo Orador";
            // 
            // Frm_Orador
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1711, 404);
            Controls.Add(groupBox1);
            MinimumSize = new Size(820, 460);
            Name = "Frm_Orador";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Orador";
            Load += Frm_Orador_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            pnlDireito.ResumeLayout(false);
            pnlBotoesDir.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlEsquerdo.ResumeLayout(false);
            pnlEsquerdo.PerformLayout();
            pnlBotoesEsq.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Panel pnlEsquerdo;
        private Label lbInf;
        private Label label1;
        private TextBox txtNomeOrador;
        private Label label3;
        private TextBox txtTelefone;
        private Label label2;
        private TextBox txtEmail;
        private Label label4;
        private ComboBox cbtxEspecialidade;
        private FlowLayoutPanel pnlBotoesEsq;
        private Button btnGuardar;
        private Button btnLimpar;
        private Button btnCancelar;
        private Panel pnlDireito;
        private DataGridView dataGridView1;
        private Label LbInfo;
        private FlowLayoutPanel pnlBotoesDir;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button button1;
        private Label label5;
        private GroupBox groupBox1;
    }
}