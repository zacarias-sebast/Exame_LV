using exame.Dal;
using exame.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ScrollBar;

namespace exame.Views
{
    public partial class Frm_Bilhete : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Bilhete BilheteParaEditar { get; set; } 

        public Frm_Bilhete()
        {
            InitializeComponent();
            CarregarComboEventos();
            CarregarComboParticipantes();

            cbtxtCategoria.SelectedIndexChanged += cbtxtCategoria_SelectedIndexChanged;
        }

        private void cbtxtCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbtxtCategoria.Text)
            {
                case "VIP":
                    txtPreco.Text = "5000";
                    break;
                case "Normal":
                    txtPreco.Text = "3000";
                    break;
                case "Estudante":
                    txtPreco.Text = "2000";
                    break;
                case "Empresa":
                    txtPreco.Text = "1000";
                    break;
                case "Gratuito":
                    txtPreco.Text = "00";
                    break;
                default:
                    txtPreco.Text = string.Empty;
                    break;
            }
        }

        private void Frm_Bilhete_Load(object sender, EventArgs e)
        {
          
            if (BilheteParaEditar != null)
            {
                cbtxtCategoria.Text = BilheteParaEditar.Categoria;
                txtPreco.Text = BilheteParaEditar.Preco.ToString();
                dataCompra.Value = BilheteParaEditar.DataCompra;
                cbtxtEstado.Text = BilheteParaEditar.Estado;
                comboBox1.SelectedValue = BilheteParaEditar.IdEvento;
                comboBox2.SelectedValue = BilheteParaEditar.IdParticipante;
            }
        }

        private void CarregarComboEventos()
        {
            var dt = EventoDal.TodosEventos();
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "nome";
            comboBox1.ValueMember = "IdEvento";
            comboBox1.SelectedIndex = -1;
        }

        private void CarregarComboParticipantes()
        {
            var dt = ParticipanteDal.TodosParticipante();
            comboBox2.DataSource = dt;
            comboBox2.DisplayMember = "nome";
            comboBox2.ValueMember = "IdParticipante";
            comboBox2.SelectedIndex = -1;
        }

        private void LimparCampos()
        {
            txtPreco.Text = string.Empty;
            dataCompra.Value = DateTime.Now;
            cbtxtCategoria.SelectedIndex = -1;
            cbtxtEstado.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnCadastar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbtxtCategoria.Text)) { LabelInfo("Categória"); return; }
            if (string.IsNullOrWhiteSpace(txtPreco.Text)) { LabelInfo("Preço"); return; }
            if (string.IsNullOrWhiteSpace(cbtxtEstado.Text)) {LabelInfo("Estado"); return; }
            if (comboBox1.SelectedIndex == -1) { LabelInfo("Evento"); return; }
            if (comboBox2.SelectedIndex == -1) { LabelInfo("Participante"); return; }

            try
            {
                if (BilheteParaEditar != null)
                {
                   
                    Bilhete bilhete = new Bilhete()
                    {
                        IdBilhete = BilheteParaEditar.IdBilhete,
                        Categoria = cbtxtCategoria.Text,
                        Preco = float.Parse(txtPreco.Text),
                        DataCompra = dataCompra.Value,
                        Estado = cbtxtEstado.Text,
                        IdEvento = Convert.ToInt32(comboBox1.SelectedValue),
                        IdParticipante = Convert.ToInt32(comboBox2.SelectedValue)
                    };

                    bool resultado = BilheteDal.Actualizar(bilhete);

                    if (resultado)
                    {
                        MessageBox.Show("Bilhete actualizado com sucesso!","Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Bilhete.","Erro", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    
                    Bilhete novoBilhete = new Bilhete()
                    {
                        Categoria = cbtxtCategoria.Text,
                        Preco = float.Parse(txtPreco.Text),
                        DataCompra = dataCompra.Value,
                        Estado = cbtxtEstado.Text,
                        IdEvento = Convert.ToInt32(comboBox1.SelectedValue),
                        IdParticipante = Convert.ToInt32(comboBox2.SelectedValue)
                    };

                    MessageBox.Show(BilheteDal.Inserir(novoBilhete));
                    LimparCampos();
                }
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