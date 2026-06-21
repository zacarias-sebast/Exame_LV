namespace exame
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            arquivoToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            eventoToolStripMenuItem = new ToolStripMenuItem();
            novoEventoToolStripMenuItem = new ToolStripMenuItem();
            listarEventoToolStripMenuItem = new ToolStripMenuItem();
            oradorToolStripMenuItem = new ToolStripMenuItem();
            novoOradorToolStripMenuItem = new ToolStripMenuItem();
            listarOradorToolStripMenuItem = new ToolStripMenuItem();
            participanteToolStripMenuItem = new ToolStripMenuItem();
            novoParticipanteToolStripMenuItem = new ToolStripMenuItem();
            listarParticipanteToolStripMenuItem = new ToolStripMenuItem();
            patrocinadorToolStripMenuItem = new ToolStripMenuItem();
            novoPatrocinadorToolStripMenuItem = new ToolStripMenuItem();
            listarPatrocinadorToolStripMenuItem = new ToolStripMenuItem();
            sessToolStripMenuItem = new ToolStripMenuItem();
            novaSessãoToolStripMenuItem = new ToolStripMenuItem();
            listarSessãoToolStripMenuItem = new ToolStripMenuItem();
            bilheteToolStripMenuItem = new ToolStripMenuItem();
            novoBilheteToolStripMenuItem = new ToolStripMenuItem();
            listarBilheteToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { arquivoToolStripMenuItem, eventoToolStripMenuItem, oradorToolStripMenuItem, participanteToolStripMenuItem, patrocinadorToolStripMenuItem, sessToolStripMenuItem, bilheteToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1067, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // arquivoToolStripMenuItem
            // 
            arquivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sairToolStripMenuItem });
            arquivoToolStripMenuItem.Name = "arquivoToolStripMenuItem";
            arquivoToolStripMenuItem.Size = new Size(91, 29);
            arquivoToolStripMenuItem.Text = "Arquivo";
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(143, 34);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // eventoToolStripMenuItem
            // 
            eventoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoEventoToolStripMenuItem, listarEventoToolStripMenuItem });
            eventoToolStripMenuItem.Name = "eventoToolStripMenuItem";
            eventoToolStripMenuItem.Size = new Size(82, 29);
            eventoToolStripMenuItem.Text = "Evento";
            // 
            // novoEventoToolStripMenuItem
            // 
            novoEventoToolStripMenuItem.Name = "novoEventoToolStripMenuItem";
            novoEventoToolStripMenuItem.Size = new Size(217, 34);
            novoEventoToolStripMenuItem.Text = "Novo Evento";
            novoEventoToolStripMenuItem.Click += novoEventoToolStripMenuItem_Click;
            // 
            // listarEventoToolStripMenuItem
            // 
            listarEventoToolStripMenuItem.Name = "listarEventoToolStripMenuItem";
            listarEventoToolStripMenuItem.Size = new Size(217, 34);
            listarEventoToolStripMenuItem.Text = "Listar Evento";
            listarEventoToolStripMenuItem.Click += listarEventoToolStripMenuItem_Click;
            // 
            // oradorToolStripMenuItem
            // 
            oradorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoOradorToolStripMenuItem, listarOradorToolStripMenuItem });
            oradorToolStripMenuItem.Name = "oradorToolStripMenuItem";
            oradorToolStripMenuItem.Size = new Size(85, 29);
            oradorToolStripMenuItem.Text = "Orador";
            // 
            // novoOradorToolStripMenuItem
            // 
            novoOradorToolStripMenuItem.Name = "novoOradorToolStripMenuItem";
            novoOradorToolStripMenuItem.Size = new Size(220, 34);
            novoOradorToolStripMenuItem.Text = "Novo Orador";
            novoOradorToolStripMenuItem.Click += novoOradorToolStripMenuItem_Click;
            // 
            // listarOradorToolStripMenuItem
            // 
            listarOradorToolStripMenuItem.Name = "listarOradorToolStripMenuItem";
            listarOradorToolStripMenuItem.Size = new Size(220, 34);
            listarOradorToolStripMenuItem.Text = "Listar Orador";
            listarOradorToolStripMenuItem.Click += listarOradorToolStripMenuItem_Click;
            // 
            // participanteToolStripMenuItem
            // 
            participanteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoParticipanteToolStripMenuItem, listarParticipanteToolStripMenuItem });
            participanteToolStripMenuItem.Name = "participanteToolStripMenuItem";
            participanteToolStripMenuItem.Size = new Size(119, 29);
            participanteToolStripMenuItem.Text = "Participante";
            // 
            // novoParticipanteToolStripMenuItem
            // 
            novoParticipanteToolStripMenuItem.Name = "novoParticipanteToolStripMenuItem";
            novoParticipanteToolStripMenuItem.Size = new Size(254, 34);
            novoParticipanteToolStripMenuItem.Text = "Novo Participante";
            novoParticipanteToolStripMenuItem.Click += novoParticipanteToolStripMenuItem_Click;
            // 
            // listarParticipanteToolStripMenuItem
            // 
            listarParticipanteToolStripMenuItem.Name = "listarParticipanteToolStripMenuItem";
            listarParticipanteToolStripMenuItem.Size = new Size(254, 34);
            listarParticipanteToolStripMenuItem.Text = "Listar Participante";
            listarParticipanteToolStripMenuItem.Click += listarParticipanteToolStripMenuItem_Click;
            // 
            // patrocinadorToolStripMenuItem
            // 
            patrocinadorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoPatrocinadorToolStripMenuItem, listarPatrocinadorToolStripMenuItem });
            patrocinadorToolStripMenuItem.Name = "patrocinadorToolStripMenuItem";
            patrocinadorToolStripMenuItem.Size = new Size(128, 29);
            patrocinadorToolStripMenuItem.Text = "Patrocinador";
            // 
            // novoPatrocinadorToolStripMenuItem
            // 
            novoPatrocinadorToolStripMenuItem.Name = "novoPatrocinadorToolStripMenuItem";
            novoPatrocinadorToolStripMenuItem.Size = new Size(263, 34);
            novoPatrocinadorToolStripMenuItem.Text = "Novo Patrocinador";
            novoPatrocinadorToolStripMenuItem.Click += novoPatrocinadorToolStripMenuItem_Click;
            // 
            // listarPatrocinadorToolStripMenuItem
            // 
            listarPatrocinadorToolStripMenuItem.Name = "listarPatrocinadorToolStripMenuItem";
            listarPatrocinadorToolStripMenuItem.Size = new Size(263, 34);
            listarPatrocinadorToolStripMenuItem.Text = "Listar Patrocinador";
            listarPatrocinadorToolStripMenuItem.Click += listarPatrocinadorToolStripMenuItem_Click;
            // 
            // sessToolStripMenuItem
            // 
            sessToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novaSessãoToolStripMenuItem, listarSessãoToolStripMenuItem });
            sessToolStripMenuItem.Name = "sessToolStripMenuItem";
            sessToolStripMenuItem.Size = new Size(83, 29);
            sessToolStripMenuItem.Text = "Sessão";
            // 
            // novaSessãoToolStripMenuItem
            // 
            novaSessãoToolStripMenuItem.Name = "novaSessãoToolStripMenuItem";
            novaSessãoToolStripMenuItem.Size = new Size(216, 34);
            novaSessãoToolStripMenuItem.Text = "Nova Sessão";
            novaSessãoToolStripMenuItem.Click += novaSessãoToolStripMenuItem_Click;
            // 
            // listarSessãoToolStripMenuItem
            // 
            listarSessãoToolStripMenuItem.Name = "listarSessãoToolStripMenuItem";
            listarSessãoToolStripMenuItem.Size = new Size(216, 34);
            listarSessãoToolStripMenuItem.Text = "Listar Sessão";
            listarSessãoToolStripMenuItem.Click += listarSessãoToolStripMenuItem_Click;
            // 
            // bilheteToolStripMenuItem
            // 
            bilheteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoBilheteToolStripMenuItem, listarBilheteToolStripMenuItem });
            bilheteToolStripMenuItem.Name = "bilheteToolStripMenuItem";
            bilheteToolStripMenuItem.Size = new Size(80, 29);
            bilheteToolStripMenuItem.Text = "Bilhete";
            // 
            // novoBilheteToolStripMenuItem
            // 
            novoBilheteToolStripMenuItem.Name = "novoBilheteToolStripMenuItem";
            novoBilheteToolStripMenuItem.Size = new Size(270, 34);
            novoBilheteToolStripMenuItem.Text = "Novo Bilhete";
            novoBilheteToolStripMenuItem.Click += novoBilheteToolStripMenuItem_Click;
            // 
            // listarBilheteToolStripMenuItem
            // 
            listarBilheteToolStripMenuItem.Name = "listarBilheteToolStripMenuItem";
            listarBilheteToolStripMenuItem.Size = new Size(270, 34);
            listarBilheteToolStripMenuItem.Text = "Listar Bilhete";
            listarBilheteToolStripMenuItem.Click += listarBilheteToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1067, 477);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem arquivoToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ToolStripMenuItem eventoToolStripMenuItem;
        private ToolStripMenuItem novoEventoToolStripMenuItem;
        private ToolStripMenuItem listarEventoToolStripMenuItem;
        private ToolStripMenuItem oradorToolStripMenuItem;
        private ToolStripMenuItem novoOradorToolStripMenuItem;
        private ToolStripMenuItem listarOradorToolStripMenuItem;
        private ToolStripMenuItem participanteToolStripMenuItem;
        private ToolStripMenuItem novoParticipanteToolStripMenuItem;
        private ToolStripMenuItem listarParticipanteToolStripMenuItem;
        private ToolStripMenuItem patrocinadorToolStripMenuItem;
        private ToolStripMenuItem novoPatrocinadorToolStripMenuItem;
        private ToolStripMenuItem listarPatrocinadorToolStripMenuItem;
        private ToolStripMenuItem sessToolStripMenuItem;
        private ToolStripMenuItem novaSessãoToolStripMenuItem;
        private ToolStripMenuItem listarSessãoToolStripMenuItem;
        private ToolStripMenuItem bilheteToolStripMenuItem;
        private ToolStripMenuItem novoBilheteToolStripMenuItem;
        private ToolStripMenuItem listarBilheteToolStripMenuItem;
    }
}
