using System;
using exame.Dal;
using exame.Models;
using System;
using System.Windows.Forms;

namespace exame.Views
{
    public partial class Frm_Login : Form
    {
        public Frm_Login()
        {
            InitializeComponent();

            txtSenha.PasswordChar = '*';
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Informe o nome de usuário.");
                txtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Informe a senha.");
                txtSenha.Focus();
                return;
            }

            Usuario usuario = UsuarioDal.Autenticar(nome, senha);

            if (usuario != null)
            {
                MessageBox.Show($"Bem-vindo, {usuario.Nome}!");

                Form1 telaPrincipal = new Form1();
                telaPrincipal.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Nome ou senha incorretos.");
                txtSenha.Clear();
                txtSenha.Focus();
            }
        }
    }
}


