namespace exame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnSair = new Button();
            btnBilhete = new Button();
            btnSessao = new Button();
            btnPatrocinador = new Button();
            btnParticipante = new Button();
            btnOrador = new Button();
            btnEvento = new Button();
            lblLogo = new Label();
            pnlConteudo = new Panel();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnSair);
            pnlSidebar.Controls.Add(btnBilhete);
            pnlSidebar.Controls.Add(btnSessao);
            pnlSidebar.Controls.Add(btnPatrocinador);
            pnlSidebar.Controls.Add(btnParticipante);
            pnlSidebar.Controls.Add(btnOrador);
            pnlSidebar.Controls.Add(btnEvento);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 548);
            pnlSidebar.TabIndex = 0;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(45, 33, 33);
            btnSair.Cursor = Cursors.Hand;
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 11F);
            btnSair.ForeColor = Color.FromArgb(252, 165, 165);
            btnSair.Location = new Point(15, 400);
            btnSair.Name = "btnSair";
            btnSair.Padding = new Padding(15, 0, 0, 0);
            btnSair.Size = new Size(190, 45);
            btnSair.TabIndex = 7;
            btnSair.Text = "Sair";
            btnSair.TextAlign = ContentAlignment.MiddleLeft;
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += sairToolStripMenuItem_Click;
            // 
            // btnBilhete
            // 
            btnBilhete.BackColor = Color.FromArgb(30, 41, 59);
            btnBilhete.Cursor = Cursors.Hand;
            btnBilhete.FlatAppearance.BorderSize = 0;
            btnBilhete.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnBilhete.FlatStyle = FlatStyle.Flat;
            btnBilhete.Font = new Font("Segoe UI", 11F);
            btnBilhete.ForeColor = Color.White;
            btnBilhete.Location = new Point(15, 350);
            btnBilhete.Name = "btnBilhete";
            btnBilhete.Padding = new Padding(15, 0, 0, 0);
            btnBilhete.Size = new Size(190, 45);
            btnBilhete.TabIndex = 6;
            btnBilhete.Text = "Bilhete";
            btnBilhete.TextAlign = ContentAlignment.MiddleLeft;
            btnBilhete.UseVisualStyleBackColor = false;
            btnBilhete.Click += listarBilheteToolStripMenuItem_Click;
            // 
            // btnSessao
            // 
            btnSessao.BackColor = Color.FromArgb(30, 41, 59);
            btnSessao.Cursor = Cursors.Hand;
            btnSessao.FlatAppearance.BorderSize = 0;
            btnSessao.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnSessao.FlatStyle = FlatStyle.Flat;
            btnSessao.Font = new Font("Segoe UI", 11F);
            btnSessao.ForeColor = Color.White;
            btnSessao.Location = new Point(15, 300);
            btnSessao.Name = "btnSessao";
            btnSessao.Padding = new Padding(15, 0, 0, 0);
            btnSessao.Size = new Size(190, 45);
            btnSessao.TabIndex = 5;
            btnSessao.Text = "Sessão";
            btnSessao.TextAlign = ContentAlignment.MiddleLeft;
            btnSessao.UseVisualStyleBackColor = false;
            btnSessao.Click += listarSessãoToolStripMenuItem_Click;
            // 
            // btnPatrocinador
            // 
            btnPatrocinador.BackColor = Color.FromArgb(30, 41, 59);
            btnPatrocinador.Cursor = Cursors.Hand;
            btnPatrocinador.FlatAppearance.BorderSize = 0;
            btnPatrocinador.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnPatrocinador.FlatStyle = FlatStyle.Flat;
            btnPatrocinador.Font = new Font("Segoe UI", 11F);
            btnPatrocinador.ForeColor = Color.White;
            btnPatrocinador.Location = new Point(15, 250);
            btnPatrocinador.Name = "btnPatrocinador";
            btnPatrocinador.Padding = new Padding(15, 0, 0, 0);
            btnPatrocinador.Size = new Size(190, 45);
            btnPatrocinador.TabIndex = 4;
            btnPatrocinador.Text = "Patrocinador";
            btnPatrocinador.TextAlign = ContentAlignment.MiddleLeft;
            btnPatrocinador.UseVisualStyleBackColor = false;
            btnPatrocinador.Click += listarPatrocinadorToolStripMenuItem_Click;
            // 
            // btnParticipante
            // 
            btnParticipante.BackColor = Color.FromArgb(30, 41, 59);
            btnParticipante.Cursor = Cursors.Hand;
            btnParticipante.FlatAppearance.BorderSize = 0;
            btnParticipante.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnParticipante.FlatStyle = FlatStyle.Flat;
            btnParticipante.Font = new Font("Segoe UI", 11F);
            btnParticipante.ForeColor = Color.White;
            btnParticipante.Location = new Point(15, 200);
            btnParticipante.Name = "btnParticipante";
            btnParticipante.Padding = new Padding(15, 0, 0, 0);
            btnParticipante.Size = new Size(190, 45);
            btnParticipante.TabIndex = 3;
            btnParticipante.Text = "Participante";
            btnParticipante.TextAlign = ContentAlignment.MiddleLeft;
            btnParticipante.UseVisualStyleBackColor = false;
            btnParticipante.Click += listarParticipanteToolStripMenuItem_Click;
            // 
            // btnOrador
            // 
            btnOrador.BackColor = Color.FromArgb(30, 41, 59);
            btnOrador.Cursor = Cursors.Hand;
            btnOrador.FlatAppearance.BorderSize = 0;
            btnOrador.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnOrador.FlatStyle = FlatStyle.Flat;
            btnOrador.Font = new Font("Segoe UI", 11F);
            btnOrador.ForeColor = Color.White;
            btnOrador.Location = new Point(15, 150);
            btnOrador.Name = "btnOrador";
            btnOrador.Padding = new Padding(15, 0, 0, 0);
            btnOrador.Size = new Size(190, 45);
            btnOrador.TabIndex = 2;
            btnOrador.Text = "Orador";
            btnOrador.TextAlign = ContentAlignment.MiddleLeft;
            btnOrador.UseVisualStyleBackColor = false;
            btnOrador.Click += listarOradorToolStripMenuItem_Click;
            // 
            // btnEvento
            // 
            btnEvento.BackColor = Color.FromArgb(30, 41, 59);
            btnEvento.Cursor = Cursors.Hand;
            btnEvento.FlatAppearance.BorderSize = 0;
            btnEvento.FlatStyle = FlatStyle.Flat;
            btnEvento.Font = new Font("Segoe UI", 11F);
            btnEvento.ForeColor = Color.White;
            btnEvento.Location = new Point(15, 100);
            btnEvento.Name = "btnEvento";
            btnEvento.Padding = new Padding(15, 0, 0, 0);
            btnEvento.Size = new Size(190, 45);
            btnEvento.TabIndex = 1;
            btnEvento.Text = "Evento";
            btnEvento.TextAlign = ContentAlignment.MiddleLeft;
            btnEvento.UseVisualStyleBackColor = false;
            btnEvento.Click += listarEventoToolStripMenuItem_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(28, 9);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(137, 67);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Menu";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlConteudo
            // 
            pnlConteudo.BackColor = Color.FromArgb(241, 245, 249);
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.Location = new Point(220, 0);
            pnlConteudo.Name = "pnlConteudo";
            pnlConteudo.Size = new Size(1191, 548);
            pnlConteudo.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1411, 548);
            Controls.Add(pnlConteudo);
            Controls.Add(pnlSidebar);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestão de eventos";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Button btnEvento;
        private Button btnOrador;
        private Button btnParticipante;
        private Button btnPatrocinador;
        private Button btnSessao;
        private Button btnBilhete;
        private Button btnSair;
        private Panel pnlConteudo;
    }
}