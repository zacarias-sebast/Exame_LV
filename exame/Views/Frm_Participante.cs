using exame.Dal;
using exame.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace exame.Views
{
    public partial class Frm_Participante : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Partrocinador ParticipanteParaEditar { get; set; }

        public Frm_Participante()
        {
            InitializeComponent();
            Carregar();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private void Carregar()
        {
            dataGridView1.DataSource = ParticipanteDal.TodosParticipante();
            dataGridView1.ReadOnly = true;
            dataGridView1.Columns["IdParticipante"].Visible = false;

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpar()
        {
            txtNome.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefone.Text = string.Empty;
        }
        private void LabelInfo(string text)
        {
            lbnfo.Text = $"O Campo {text} é obrigatório!";
            lbnfo.ForeColor = Color.Red;
            lbnfo.Visible = true;
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNome.Text)) { LabelInfo("Nome"); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { LabelInfo("Email"); return; }
            if (string.IsNullOrWhiteSpace(txtTelefone.Text)) { LabelInfo("Telefone"); return; }

            try
            {
                if (ParticipanteParaEditar != null)
                {
                    Partrocinador part = new Partrocinador()
                    {
                        Nome = txtNome.Text,
                        Email = txtEmail.Text,
                        Telefone = txtTelefone.Text
                    };

                    bool resultado = ParticipanteDal.Actualizar(part);

                    if (resultado)
                    {
                        MessageBox.Show("Participante actualizado com sucesso!");
                        Limpar();

                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Participante.");
                    }
                }
                else
                {

                    Partrocinador novoParticipante = new Partrocinador()
                    {
                        Nome = txtNome.Text,
                        Email = txtEmail.Text,
                        Telefone = txtTelefone.Text

                    };

                    bool resultado = ParticipanteDal.Inserir(novoParticipante);

                    if (resultado)
                    {
                        MessageBox.Show(" Participante cadastrado com sucesso!");
                        Limpar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar Participante.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Frm_Participante_Load(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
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

                if (linha.Cells["IdParticipante"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um Patrocinador válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show("Deseja eliminar o registo?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idParticipante = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdParticipante"].Value);

                    bool resultado = ParticipanteDal.Eliminar(idParticipante);

                    if (resultado)
                    {
                        MessageBox.Show("Participante eliminado com sucesso!", "Mesangem", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Participante não encontrado.", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
    
}

