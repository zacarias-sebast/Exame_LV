namespace exame.Views
{
    partial class Frm_Evento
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
            groupBox1 = new GroupBox();
            cbtxtEstado = new ComboBox();
            lbInf = new Label();
            cbtxtEvento = new ComboBox();
            btCancelar = new Button();
            btnLimpar = new Button();
            btnCadastar = new Button();
            label7 = new Label();
            label6 = new Label();
            dataFim = new DateTimePicker();
            dataInicio = new DateTimePicker();
            label5 = new Label();
            txtCapacidade = new TextBox();
            txtLocal = new TextBox();
            txtNomeEventos = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnNovaSessao = new Button();
            label8 = new Label();
            button1 = new Button();
            LbInfo = new Label();
            btnActualizar = new Button();
            btnEliminar = new Button();
            tabelaListarEventos = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaListarEventos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbtxtEstado);
            groupBox1.Controls.Add(lbInf);
            groupBox1.Controls.Add(cbtxtEvento);
            groupBox1.Controls.Add(btCancelar);
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(btnCadastar);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(dataFim);
            groupBox1.Controls.Add(dataInicio);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtCapacidade);
            groupBox1.Controls.Add(txtLocal);
            groupBox1.Controls.Add(txtNomeEventos);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Stencil", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(981, 324);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Novo Evento";
            // 
            // cbtxtEstado
            // 
            cbtxtEstado.FormattingEnabled = true;
            cbtxtEstado.Items.AddRange(new object[] { "Planeado  ", "EmAndamento", "Concluido", "Cancelado" });
            cbtxtEstado.Location = new Point(145, 225);
            cbtxtEstado.Name = "cbtxtEstado";
            cbtxtEstado.Size = new Size(331, 32);
            cbtxtEstado.TabIndex = 38;
            // 
            // lbInf
            // 
            lbInf.AutoSize = true;
            lbInf.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbInf.ForeColor = Color.Black;
            lbInf.Location = new Point(15, 257);
            lbInf.Name = "lbInf";
            lbInf.Size = new Size(20, 30);
            lbInf.TabIndex = 18;
            lbInf.Text = ".";
            // 
            // cbtxtEvento
            // 
            cbtxtEvento.FormattingEnabled = true;
            cbtxtEvento.Items.AddRange(new object[] { "Conferencia", "Workshop ", "Seminario ", "Congresso", "Palestra", " Outro" });
            cbtxtEvento.Location = new Point(615, 163);
            cbtxtEvento.Name = "cbtxtEvento";
            cbtxtEvento.Size = new Size(356, 32);
            cbtxtEvento.TabIndex = 37;
            // 
            // btCancelar
            // 
            btCancelar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btCancelar.Location = new Point(839, 225);
            btCancelar.Name = "btCancelar";
            btCancelar.Size = new Size(132, 42);
            btCancelar.TabIndex = 35;
            btCancelar.Text = "Sair";
            btCancelar.UseVisualStyleBackColor = true;
            btCancelar.Click += btCancelar_Click_1;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(700, 225);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(133, 42);
            btnLimpar.TabIndex = 34;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click_1;
            // 
            // btnCadastar
            // 
            btnCadastar.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastar.Location = new Point(521, 225);
            btnCadastar.Name = "btnCadastar";
            btnCadastar.Size = new Size(162, 42);
            btnCadastar.TabIndex = 33;
            btnCadastar.Text = "Guardar";
            btnCadastar.UseVisualStyleBackColor = true;
            btnCadastar.Click += btnCadastar_Click_1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(7, 225);
            label7.Name = "label7";
            label7.Size = new Size(92, 32);
            label7.TabIndex = 32;
            label7.Text = "Estado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(495, 158);
            label6.Name = "label6";
            label6.Size = new Size(94, 32);
            label6.TabIndex = 31;
            label6.Text = "Evento";
            // 
            // dataFim
            // 
            dataFim.Location = new Point(619, 108);
            dataFim.Name = "dataFim";
            dataFim.Size = new Size(352, 31);
            dataFim.TabIndex = 30;
            // 
            // dataInicio
            // 
            dataInicio.Location = new Point(145, 111);
            dataInicio.Name = "dataInicio";
            dataInicio.Size = new Size(331, 31);
            dataInicio.TabIndex = 29;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(495, 111);
            label5.Name = "label5";
            label5.Size = new Size(118, 32);
            label5.TabIndex = 28;
            label5.Text = "Data Fim";
            // 
            // txtCapacidade
            // 
            txtCapacidade.Location = new Point(151, 158);
            txtCapacidade.MaxLength = 5;
            txtCapacidade.Name = "txtCapacidade";
            txtCapacidade.Size = new Size(325, 31);
            txtCapacidade.TabIndex = 27;
            // 
            // txtLocal
            // 
            txtLocal.Location = new Point(585, 58);
            txtLocal.Name = "txtLocal";
            txtLocal.Size = new Size(386, 31);
            txtLocal.TabIndex = 26;
            // 
            // txtNomeEventos
            // 
            txtNomeEventos.Location = new Point(105, 58);
            txtNomeEventos.Name = "txtNomeEventos";
            txtNomeEventos.Size = new Size(371, 31);
            txtNomeEventos.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 158);
            label4.Name = "label4";
            label4.Size = new Size(145, 32);
            label4.TabIndex = 24;
            label4.Text = "Capacidade";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 108);
            label3.Name = "label3";
            label3.Size = new Size(139, 32);
            label3.TabIndex = 23;
            label3.Text = "Data Inicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(495, 58);
            label2.Name = "label2";
            label2.Size = new Size(74, 32);
            label2.TabIndex = 22;
            label2.Text = "Local";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 58);
            label1.Name = "label1";
            label1.Size = new Size(84, 32);
            label1.TabIndex = 21;
            label1.Text = "Nome";
            // 
            // btnNovaSessao
            // 
            btnNovaSessao.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNovaSessao.Location = new Point(820, 593);
            btnNovaSessao.Name = "btnNovaSessao";
            btnNovaSessao.Size = new Size(177, 48);
            btnNovaSessao.TabIndex = 28;
            btnNovaSessao.Text = "Nova Sessão";
            btnNovaSessao.UseVisualStyleBackColor = true;
            btnNovaSessao.Click += btnNovaSessao_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(-3, 613);
            label8.Name = "label8";
            label8.Size = new Size(18, 28);
            label8.TabIndex = 27;
            label8.Text = ".";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(377, 593);
            button1.Name = "button1";
            button1.Size = new Size(151, 48);
            button1.TabIndex = 26;
            button1.Text = "Adicionar";
            button1.UseVisualStyleBackColor = true;
            // 
            // LbInfo
            // 
            LbInfo.AutoSize = true;
            LbInfo.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LbInfo.Location = new Point(-3, 629);
            LbInfo.Name = "LbInfo";
            LbInfo.Size = new Size(18, 28);
            LbInfo.TabIndex = 25;
            LbInfo.Text = ".";
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(667, 593);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(147, 48);
            btnActualizar.TabIndex = 24;
            btnActualizar.Text = "alterar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(543, 593);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(118, 48);
            btnEliminar.TabIndex = 23;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // tabelaListarEventos
            // 
            tabelaListarEventos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabelaListarEventos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabelaListarEventos.Location = new Point(-3, 342);
            tabelaListarEventos.Name = "tabelaListarEventos";
            tabelaListarEventos.RowHeadersWidth = 62;
            tabelaListarEventos.Size = new Size(1000, 242);
            tabelaListarEventos.TabIndex = 22;
            // 
            // Frm_Evento
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1009, 662);
            Controls.Add(btnNovaSessao);
            Controls.Add(label8);
            Controls.Add(button1);
            Controls.Add(LbInfo);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(tabelaListarEventos);
            Controls.Add(groupBox1);
            Name = "Frm_Evento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Evento";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaListarEventos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox1;
        private ComboBox cbtxtEstado;
        private Label lbInf;
        private ComboBox cbtxtEvento;
        private Button btCancelar;
        private Button btnLimpar;
        private Button btnCadastar;
        private Label label7;
        private Label label6;
        private DateTimePicker dataFim;
        private DateTimePicker dataInicio;
        private Label label5;
        private TextBox txtCapacidade;
        private TextBox txtLocal;
        private TextBox txtNomeEventos;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnNovaSessao;
        private Label label8;
        private Button button1;
        private Label LbInfo;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView tabelaListarEventos;
    }
}