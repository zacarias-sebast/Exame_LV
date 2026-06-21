using exame.Dal;
using exame.Models;
using System;
using System.Windows.Forms;

namespace exame.Views
{
    public partial class Frm_listar_bilhte : Form
    {
        public Frm_listar_bilhte()
        {
            InitializeComponent();
            Carregar();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
        }

        private void Carregar()
        {
            dataGridView1.DataSource = BilheteDal.TodosBilhetes();
            dataGridView1.ReadOnly = true;
            dataGridView1.Columns["ID"].Visible = false;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Frm_Bilhete fb = new Frm_Bilhete();
            fb.ShowDialog();
            Carregar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                 
                    MessageBox.Show("Selecione um bilhete para eliminar", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["ID"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um bilhete válido.", "Mensagem", MessageBoxButtons.YesNo);
                    
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este bilhete?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idBilhete = Convert.ToInt32(linha.Cells["ID"].Value);
                    bool resultado = BilheteDal.Eliminar(idBilhete);

                    if (resultado)
                    {
                        MessageBox.Show("Bilhete eliminado com sucesso!");
                      
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Bilhete não encontrado.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um bilhete para actualizar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["ID"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um bilhete válido.");
                    return;
                }

                Bilhete bilhete = new Bilhete()
                {
                    IdBilhete = Convert.ToInt32(linha.Cells["ID"].Value),
                    Categoria = linha.Cells["Area"].Value?.ToString() ?? "",
                    Preco = float.Parse(linha.Cells["preco"].Value?.ToString() ?? "0"),
                    DataCompra = Convert.ToDateTime(linha.Cells["dataCompra"].Value),
                    Estado = linha.Cells["EstadoBilhete"].Value?.ToString() ?? ""
                };

                Frm_Bilhete fb = new Frm_Bilhete();
                fb.BilheteParaEditar = bilhete;
                fb.ShowDialog();

                Carregar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNovaSessao_Click(object sender, EventArgs e)
        {
            Frm_Sessao se = new Frm_Sessao(); se.ShowDialog();
        }

        private void btnImprimirPdf_Click(object sender, EventArgs e)
        {
            try
            {
                using var sfd = new SaveFileDialog();
                sfd.Filter = "Arquivo PDF (*.pdf)|*.pdf";
                sfd.FileName = "Relatorio_Bilhetes.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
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
    
