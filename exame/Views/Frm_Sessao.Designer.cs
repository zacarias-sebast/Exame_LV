namespace exame.Views
{
    partial class Frm_Sessao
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
            btCancelar = new Button();
            btnLimpar = new Button();
            btnCadastar = new Button();
            label5 = new Label();
            txtTitulos = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            LbInfo = new Label();
            txtSala = new ComboBox();
            comboBoxEvento = new ComboBox();
            label4 = new Label();
            dataFim = new DateTimePicker();
            dataInicio = new DateTimePicker();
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
            // btCancelar
            // 
            btCancelar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btCancelar.Location = new Point(437, 281);
            btCancelar.Name = "btCancelar";
            btCancelar.Size = new Size(132, 42);
            btCancelar.TabIndex = 54;
            btCancelar.Text = "Sair";
            btCancelar.UseVisualStyleBackColor = true;
            btCancelar.Click += btCancelar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(288, 281);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(133, 42);
            btnLimpar.TabIndex = 53;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnCadastar
            // 
            btnCadastar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastar.Location = new Point(120, 281);
            btnCadastar.Name = "btnCadastar";
            btnCadastar.Size = new Size(162, 42);
            btnCadastar.TabIndex = 52;
            btnCadastar.Text = "Guardar";
            btnCadastar.UseVisualStyleBackColor = true;
            btnCadastar.Click += btnCadastar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 133);
            label5.Name = "label5";
            label5.Size = new Size(213, 32);
            label5.TabIndex = 47;
            label5.Text = "Hora de terminio";
            // 
            // txtTitulos
            // 
            txtTitulos.Location = new Point(108, 34);
            txtTitulos.Name = "txtTitulos";
            txtTitulos.Size = new Size(461, 31);
            txtTitulos.TabIndex = 44;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 83);
            label3.Name = "label3";
            label3.Size = new Size(177, 32);
            label3.TabIndex = 42;
            label3.Text = "Hora de Inicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 182);
            label2.Name = "label2";
            label2.Size = new Size(61, 32);
            label2.TabIndex = 41;
            label2.Text = "Sala";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 31);
            label1.Name = "label1";
            label1.Size = new Size(83, 32);
            label1.TabIndex = 40;
            label1.Text = "Titulo";
            // 
            // LbInfo
            // 
            LbInfo.AutoSize = true;
            LbInfo.Location = new Point(12, 326);
            LbInfo.Name = "LbInfo";
            LbInfo.Size = new Size(16, 25);
            LbInfo.TabIndex = 55;
            LbInfo.Text = ".";
            // 
            // txtSala
            // 
            txtSala.FormattingEnabled = true;
            txtSala.Items.AddRange(new object[] { "Sala de Reuniões", "Sala de eventos", "Outros" });
            txtSala.Location = new Point(108, 181);
            txtSala.Name = "txtSala";
            txtSala.Size = new Size(461, 33);
            txtSala.TabIndex = 56;
            // 
            // comboBoxEvento
            // 
            comboBoxEvento.FormattingEnabled = true;
            comboBoxEvento.Location = new Point(244, 234);
            comboBoxEvento.Name = "comboBoxEvento";
            comboBoxEvento.Size = new Size(325, 33);
            comboBoxEvento.TabIndex = 21;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 235);
            label4.Name = "label4";
            label4.Size = new Size(210, 32);
            label4.TabIndex = 58;
            label4.Text = "Selecione Evento";
            // 
            // dataFim
            // 
            dataFim.Format = DateTimePickerFormat.Time;
            dataFim.Location = new Point(238, 134);
            dataFim.Name = "dataFim";
            dataFim.ShowUpDown = true;
            dataFim.Size = new Size(331, 31);
            dataFim.TabIndex = 9;
            // 
            // dataInicio
            // 
            dataInicio.Format = DateTimePickerFormat.Time;
            dataInicio.Location = new Point(238, 84);
            dataInicio.Name = "dataInicio";
            dataInicio.ShowUpDown = true;
            dataInicio.Size = new Size(331, 31);
            dataInicio.TabIndex = 8;
            // 
            // Frm_Sessao
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(583, 360);
            Controls.Add(label4);
            Controls.Add(comboBoxEvento);
            Controls.Add(txtSala);
            Controls.Add(LbInfo);
            Controls.Add(lbInf);
            Controls.Add(btCancelar);
            Controls.Add(btnLimpar);
            Controls.Add(btnCadastar);
            Controls.Add(dataFim);
            Controls.Add(dataInicio);
            Controls.Add(label5);
            Controls.Add(txtTitulos);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frm_Sessao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sessao";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lbInf;
        private Button btCancelar;
        private Button btnLimpar;
        private Button btnCadastar;
        private Label label5;
        private TextBox txtTitulos;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label LbInfo;
        private ComboBox txtSala;
        private ComboBox comboBoxEvento;
        private Label label4;
        private DateTimePicker dataFim;
        private DateTimePicker dataInicio;
    }
}