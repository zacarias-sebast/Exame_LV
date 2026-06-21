using exame.Dal;
using exame.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace exame.Views
{
    public partial class Frm_Patrocinador : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Patrocinador PatrocinadorParaEditar { get; set; }
        private Partrocinador patrocinadorSelecionado;
        public Frm_Patrocinador()
        {
            InitializeComponent();
            Carregar();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private void Carregar()
        {
            dataGridView1.DataSource = PatrocinadorDal.TodosPatrocinador();
            dataGridView1.ReadOnly = true;
            dataGridView1.Columns["IdPatrocinador"].Visible = false;

        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Limpar()
        {
            txtNome.Text = string.Empty;
            txtValorPatrocinio.Text = string.Empty;
            richTextBox1.Text = string.Empty;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }
        private void LabelInfo(string text)
        {
            lbnfo.Text = $"O Campo {text} é obrigatório!";
            lbnfo.ForeColor = Color.Red;
            lbnfo.Visible = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { LabelInfo("Nome"); return; }
            if (string.IsNullOrWhiteSpace(txtValorPatrocinio.Text)) { LabelInfo("ValorPatrocinio"); return; }
            if (string.IsNullOrWhiteSpace(richTextBox1.Text)) { LabelInfo("Beneficios"); return; }

            try
            {
                if (PatrocinadorParaEditar != null)
                {
                    Patrocinador partir = new Patrocinador()
                    {
                        IdPatrocinador = PatrocinadorParaEditar.IdPatrocinador,
                        Nome = txtNome.Text,
                        ValorPatrocinio = float.Parse(txtValorPatrocinio.Text),
                        Beneficios = richTextBox1.Text,
                    };

                    bool resultado = PatrocinadorDal.Actualizar(partir);

                    if (resultado)
                    {
                        MessageBox.Show("Patrocinador actualizado com sucesso!");
                        Limpar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Patrocinador.");
                    }
                }
                else
                {
                    Patrocinador novoPatrocinador = new Patrocinador()
                    {
                        Nome = txtNome.Text,
                        ValorPatrocinio = float.Parse(txtValorPatrocinio.Text),
                        Beneficios = richTextBox1.Text
                    };

                    bool resultado = PatrocinadorDal.Inserir(novoPatrocinador);

                    if (resultado)
                    {
                        MessageBox.Show("Patrocinador cadastrado com sucesso!");
                        Limpar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar Patrocinador.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Frm_Patrocinador_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {

                    MessageBox.Show("Selecione um Patrocinador para eliminar..", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["IdPatrocinador"].Value == null || linha.IsNewRow)
                {

                    MessageBox.Show("Selecione um Patrocinador válido", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Information);


                    return;
                }


                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este evento?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {

                    int IdPatrocinador = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdPatrocinador"].Value);

                    bool resultado = PatrocinadorDal.Eliminar(IdPatrocinador);

                    if (resultado)
                    {
                        MessageBox.Show("Patrocinador eliminado com sucesso!");
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Patrocinador não encontrado.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void CarregarDataGrid()
        {
            dataGridView1.DataSource = PatrocinadorDal.TodosPatrocinador();

            dataGridView1.Columns["IdPatrocinador"].Visible = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            var row = dataGridView1.CurrentRow;
            if (row == null) return;

            int idPatrocinador = Convert.ToInt32(row.Cells["IdPatrocinador"].Value);
            string nome = row.Cells["nome"].Value?.ToString() ?? "";
            string ValorPatrocinio = row.Cells["ValorPatrocinio"].Value?.ToString() ?? "";
            string Beneficios = row.Cells["Beneficios"].Value?.ToString() ?? "";


            patrocinadorSelecionado = new Partrocinador(idPatrocinador, nome, ValorPatrocinio, Beneficios);
        }
    
    }
 }


