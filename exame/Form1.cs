using exame.Views;
using System;
using System.Windows.Forms;

namespace exame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void AbrirFormulario(Form formulario)
        {
            pnlConteudo.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            formulario.AutoScroll = true;

            pnlConteudo.Controls.Add(formulario);
            formulario.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listarEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Frm_Evento());
        }

        private void listarOradorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Frm_Orador());
        }

        private void listarParticipanteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Frm_Participante());
        }

        private void listarPatrocinadorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Frm_Patrocinador());
        }

        private void listarSessãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Frm_listar_Sessao());
        }

        private void listarBilheteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Frm_listar_bilhte());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}