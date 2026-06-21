using exame.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using exame.Dal;

namespace exame.Views
{
    public partial class Frm_Sessao : Form
    {
        public Frm_Sessao()
        {
            InitializeComponent();
            CarregarComboEventos();
        }

        private void CarregarComboEventos()
        {
            var dt = EventoDal.TodosEventos();
            comboBoxEvento.DataSource = dt;
            comboBoxEvento.DisplayMember = "nome";
            comboBoxEvento.ValueMember = "IdEvento";
            comboBoxEvento.SelectedIndex = -1;
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpar()
        {
            dataInicio.Text = string.Empty;
            dataFim.Text = string.Empty;
            txtTitulos.Text = string.Empty;
            txtSala.Text = string.Empty;
            comboBoxEvento.SelectedIndex = -1;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void btnCadastar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulos.Text)) { LabelInfo("Titulo da sessão"); return; }
            if (string.IsNullOrWhiteSpace(txtSala.Text)) { LabelInfo("Sala"); return; }
            if (comboBoxEvento.SelectedIndex == -1) { LabelInfo("Evento"); return; }

            try
            {
                Sessao sessao = new Sessao()
                {
                    Título = txtTitulos.Text,
                    HoraInicio = dataInicio.Value, 
                    HoraFim = dataFim.Value,
                    Sala = txtSala.Text,
                    IdEvento = Convert.ToInt32(comboBoxEvento.SelectedValue)
                };

                MessageBox.Show(SessaoDal.Inserir(sessao));

                Limpar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void LabelInfo(string text)
        {
            LbInfo.Text = $"O Campo {text} é obrigatório!";
            LbInfo.ForeColor = Color.Red;
            LbInfo.Visible = true;
        }
    }
}