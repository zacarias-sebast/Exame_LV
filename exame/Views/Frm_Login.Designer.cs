namespace exame.Views
{
    partial class Frm_Login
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
            btnEntrar = new Button();
            label3 = new Label();
            txtSenha = new TextBox();
            txtNome = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnEntrar);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtSenha);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(22, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(766, 402);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // btnEntrar
            // 
            btnEntrar.Location = new Point(262, 328);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(251, 57);
            btnEntrar.TabIndex = 5;
            btnEntrar.Text = "Login";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(290, 32);
            label3.Name = "label3";
            label3.Size = new Size(180, 29);
            label3.TabIndex = 4;
            label3.Text = "TELA DE LOGIN";
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(205, 239);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(511, 36);
            txtSenha.TabIndex = 3;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(196, 146);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(511, 36);
            txtNome.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(59, 239);
            label2.Name = "label2";
            label2.Size = new Size(89, 29);
            label2.TabIndex = 1;
            label2.Text = "Senha";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 153);
            label1.Name = "label1";
            label1.Size = new Size(77, 29);
            label1.TabIndex = 0;
            label1.Text = "Nome";
            // 
            // Frm_Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Frm_Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frm_Login";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnEntrar;
        private Label label3;
        private TextBox txtSenha;
        private TextBox txtNome;
        private Label label2;
        private Label label1;
    }
}