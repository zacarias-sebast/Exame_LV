using exame.Views;

namespace exame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void novoEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Evento fv = new Frm_Evento();
            fv.ShowDialog();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listarEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void novoOradorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Orador fv = new Frm_Orador();
            fv.ShowDialog();
        }

        private void listarOradorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void novoParticipanteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Participante pa = new Frm_Participante();
            pa.ShowDialog();
        }

        private void listarParticipanteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void novoPatrocinadorToolStripMenuItem_Click(object sender, EventArgs e)
        {


            Frm_Patrocinador fg = new Frm_Patrocinador(); fg.ShowDialog();
        }

        private void listarPatrocinadorToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void novaSessãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Sessao ses = new Frm_Sessao(); ses.ShowDialog();
        }

        private void listarSessãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_listar_Sessao ses = new Frm_listar_Sessao();
            ses.ShowDialog();
        }

        private void novoBilheteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Bilhete bi = new Frm_Bilhete();
            bi.ShowDialog();
        }

        private void listarBilheteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_listar_bilhte nom = new Frm_listar_bilhte(); nom.ShowDialog();

        }
    }
}

