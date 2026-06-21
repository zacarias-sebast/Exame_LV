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
    public partial class Frm_listar_Sessao : Form
    {
        public Frm_listar_Sessao()
        {
            InitializeComponent();
            Carregar();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione uma Sessão para eliminar!", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["ID"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione uma Sessão válida.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar esta sessão?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idSessao = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value); // 👈 Corrigido

                    bool resultado = SessaoDal.Eliminar(idSessao);

                    if (resultado)
                    {
                       
                        MessageBox.Show("Sessão eliminada com sucesso", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                        Carregar();
                    }
                    else
                    {
                      
                        MessageBox.Show("Sessão não encontrada", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }


        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
          
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Carregar()
        {
            dataGridView1.DataSource = SessaoDal.TodosSessao();
            dataGridView1.Columns["ID"].Visible = false;
        }

        private void btnImprimirPdf_Click(object sender, EventArgs e)
        {
       
            try
            {
                using var sfd = new SaveFileDialog();
                sfd.Filter = "Arquivo PDF (*.pdf)|*.pdf";
                sfd.FileName = "Relatorio_Sessoes.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                   
                    RelatorioPdf.GerarRelatorioSessoes(sfd.FileName);
                    MessageBox.Show("Relatório gerado com sucesso!");

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar PDF: " + ex.Message);
            }
        }
    }
 }

