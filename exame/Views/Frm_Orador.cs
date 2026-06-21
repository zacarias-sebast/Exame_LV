using exame.Dal;
using exame.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace exame.Views
{
    public partial class Frm_Orador : Form
    {
        private Orador oradorSelecionado;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Orador OradorParaEditar { get; set; }

        public Frm_Orador()
        {
            InitializeComponent();
            Carregar();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private void LabelInfo(string text)
        {
            lbInf.Text = $"O Campo {text} é obrigatório!";
            lbInf.ForeColor = Color.Red;
            lbInf.Visible = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeOrador.Text)) { LabelInfo("Nome"); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { LabelInfo("Email"); return; }
            if (string.IsNullOrWhiteSpace(txtTelefone.Text)) { LabelInfo("Telefone"); return; }
            if (string.IsNullOrWhiteSpace(cbtxEspecialidade.Text)) { LabelInfo("Especialidade"); return; }

            try
            {
                if (OradorParaEditar != null)
                {
                    Orador orador = new Orador()
                    {
                        IdOrador = OradorParaEditar.IdOrador,
                        Nome = txtNomeOrador.Text,
                        Email = txtEmail.Text,
                        Telefone = txtTelefone.Text,
                        Especialidade = cbtxEspecialidade.Text
                    };

                    bool resultado = OradorDal.Actualizar(orador);

                    if (resultado)
                    {
                        MessageBox.Show("Orador actualizado com sucesso!");
                        OradorParaEditar = null;
                        LimparTela();
                        Carregar(); // 👈 Recarrega a lista
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Orador.");
                    }
                }
                else
                {
                    Orador novoOrador = new Orador()
                    {
                        Nome = txtNomeOrador.Text,
                        Email = txtEmail.Text,
                        Telefone = txtTelefone.Text,
                        Especialidade = cbtxEspecialidade.Text
                    };

                    bool resultado = OradorDal.Inserir(novoOrador);

                    if (resultado)
                    {
                        MessageBox.Show("Orador cadastrado com sucesso!");
                        LimparTela();
                        Carregar(); // 👈 Recarrega a lista
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar Orador.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Frm_Orador_Load(object sender, EventArgs e)
        {
            if (OradorParaEditar != null)
            {
                txtNomeOrador.Text = OradorParaEditar.Nome;
                txtEmail.Text = OradorParaEditar.Email;
                txtTelefone.Text = OradorParaEditar.Telefone;
                cbtxEspecialidade.Text = OradorParaEditar.Especialidade;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparTela();
            OradorParaEditar = null;
        }

        private void LimparTela()
        {
            txtNomeOrador.Text = "";
            txtEmail.Text = "";
            txtTelefone.Text = "";
            cbtxEspecialidade.Text = "";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um registo para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["IdOrador"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um Orador válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja eliminar o registo?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idOrador = Convert.ToInt32(linha.Cells["IdOrador"].Value);

                    bool resultado = OradorDal.Eliminar(idOrador);

                    if (resultado)
                    {
                        MessageBox.Show("Orador eliminado com sucesso!");
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Registo não encontrado.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Carregar()
        {
            dataGridView1.DataSource = OradorDal.TodosOrador();
            dataGridView1.Columns["IdOrador"].Visible = false;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um orador para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            OradorParaEditar = new Orador(
                Convert.ToInt32(linha.Cells["IdOrador"].Value),
                linha.Cells["nome"].Value?.ToString() ?? "",
                linha.Cells["email"].Value?.ToString() ?? "",
                linha.Cells["telefone"].Value?.ToString() ?? "",
                linha.Cells["Especialidade"].Value?.ToString() ?? ""
            );


            txtNomeOrador.Text = OradorParaEditar.Nome;
            txtEmail.Text = OradorParaEditar.Email;
            txtTelefone.Text = OradorParaEditar.Telefone;
            cbtxEspecialidade.Text = OradorParaEditar.Especialidade;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void lbInf_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}