namespace exame.Views
{
    partial class Frm_Bilhete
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
            lbInf = new Label();
            cbtxtEstado = new ComboBox();
            btCancelar = new Button();
            btnLimpar = new Button();
            btnCadastar = new Button();
            cbParticipante = new Label();
            dataCompra = new DateTimePicker();
            txtPreco = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cbtxtCategoria = new ComboBox();
            groupBox1 = new GroupBox();
            label4 = new Label();
            cbEvento = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            LbInfo = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lbInf
            // 
            lbInf.AutoSize = true;
            lbInf.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbInf.ForeColor = Color.Black;
            lbInf.Location = new Point(-70, 310);
            lbInf.Name = "lbInf";
            lbInf.Size = new Size(20, 30);
            lbInf.TabIndex = 39;
            lbInf.Text = ".";
            // 
            // cbtxtEstado
            // 
            cbtxtEstado.FormattingEnabled = true;
            cbtxtEstado.Items.AddRange(new object[] { "Pago", "Pendente", "Cancelado" });
            cbtxtEstado.Location = new Point(161, 218);
            cbtxtEstado.Name = "cbtxtEstado";
            cbtxtEstado.Size = new Size(379, 32);
            cbtxtEstado.TabIndex = 55;
            // 
            // btCancelar
            // 
            btCancelar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btCancelar.Location = new Point(627, 276);
            btCancelar.Name = "btCancelar";
            btCancelar.Size = new Size(108, 47);
            btCancelar.TabIndex = 54;
            btCancelar.Text = "Sair";
            btCancelar.UseVisualStyleBackColor = true;
            btCancelar.Click += btCancelar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(499, 276);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(122, 47);
            btnLimpar.TabIndex = 53;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnCadastar
            // 
            btnCadastar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastar.Location = new Point(375, 276);
            btnCadastar.Name = "btnCadastar";
            btnCadastar.Size = new Size(118, 47);
            btnCadastar.TabIndex = 52;
            btnCadastar.Text = "Guardar";
            btnCadastar.UseVisualStyleBackColor = true;
            btnCadastar.Click += btnCadastar_Click;
            // 
            // cbParticipante
            // 
            cbParticipante.AutoSize = true;
            cbParticipante.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbParticipante.Location = new Point(555, 172);
            cbParticipante.Name = "cbParticipante";
            cbParticipante.Size = new Size(155, 32);
            cbParticipante.TabIndex = 51;
            cbParticipante.Text = "Participante";
            // 
            // dataCompra
            // 
            dataCompra.Location = new Point(183, 172);
            dataCompra.Name = "dataCompra";
            dataCompra.Size = new Size(357, 31);
            dataCompra.TabIndex = 48;
            // 
            // txtPreco
            // 
            txtPreco.Enabled = false;
            txtPreco.Location = new Point(108, 127);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(432, 31);
            txtPreco.TabIndex = 45;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 172);
            label3.Name = "label3";
            label3.Size = new Size(171, 32);
            label3.TabIndex = 42;
            label3.Text = "Data/Compra";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 127);
            label2.Name = "label2";
            label2.Size = new Size(80, 32);
            label2.TabIndex = 41;
            label2.Text = "Preco";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 71);
            label1.Name = "label1";
            label1.Size = new Size(125, 32);
            label1.TabIndex = 40;
            label1.Text = "Categoria";
            // 
            // cbtxtCategoria
            // 
            cbtxtCategoria.FormattingEnabled = true;
            cbtxtCategoria.Items.AddRange(new object[] { "VIP", "Normal", "Estudante", "Gratuito" });
            cbtxtCategoria.Location = new Point(137, 76);
            cbtxtCategoria.Name = "cbtxtCategoria";
            cbtxtCategoria.Size = new Size(403, 32);
            cbtxtCategoria.TabIndex = 57;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveBorder;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cbEvento);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(LbInfo);
            groupBox1.Controls.Add(cbtxtCategoria);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btCancelar);
            groupBox1.Controls.Add(cbtxtEstado);
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPreco);
            groupBox1.Controls.Add(btnCadastar);
            groupBox1.Controls.Add(cbParticipante);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dataCompra);
            groupBox1.Font = new Font("Stencil", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 17);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(750, 340);
            groupBox1.TabIndex = 58;
            groupBox1.TabStop = false;
            groupBox1.Text = "Novo Bilhete";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 218);
            label4.Name = "label4";
            label4.Size = new Size(161, 32);
            label4.TabIndex = 62;
            label4.Text = "Estado do BI";
            // 
            // cbEvento
            // 
            cbEvento.AutoSize = true;
            cbEvento.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbEvento.Location = new Point(555, 76);
            cbEvento.Name = "cbEvento";
            cbEvento.Size = new Size(160, 32);
            cbEvento.TabIndex = 61;
            cbEvento.Text = "Sele/ Evento";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(546, 218);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(189, 32);
            comboBox2.TabIndex = 60;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(555, 126);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(189, 32);
            comboBox1.TabIndex = 59;
            // 
            // LbInfo
            // 
            LbInfo.AutoSize = true;
            LbInfo.Location = new Point(0, 269);
            LbInfo.Name = "LbInfo";
            LbInfo.Size = new Size(17, 24);
            LbInfo.TabIndex = 58;
            LbInfo.Text = ".";
            // 
            // Frm_Bilhete
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(774, 380);
            Controls.Add(groupBox1);
            Controls.Add(lbInf);
            Name = "Frm_Bilhete";
            Text = "_Bilhete";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbInf;
        private ComboBox cbtxtEstado;
        private Button btCancelar;
        private Button btnLimpar;
        private Button btnCadastar;
        private Label cbParticipante;
        private DateTimePicker dataCompra;
        private TextBox txtPreco;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cbtxtCategoria;
        private GroupBox groupBox1;
        private Label LbInfo;
        private Label cbEvento;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Label label4;
    }
}