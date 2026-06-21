using exame.Dal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using exame.Models;

namespace exame.Views
{
    public partial class Frm_Evento : Form
    {
        private Evento eventoSelecionado;
       
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Evento EventoParaEditar { get; set; }
        public Frm_Evento()
        {
            InitializeComponent();
            CarregarEventos();

            tabelaListarEventos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaListarEventos.MultiSelect = false;
            tabelaListarEventos.ReadOnly = true;
        }
        private void CarregarEventos()
        {
            // redireciona para o método que popula a tabela
            Carregar();
        }
        private void Carregar()
        {
            tabelaListarEventos.DataSource = EventoDal.TodosEventos();
            tabelaListarEventos.ReadOnly = true;

            // Oculta o ID visualmente mas mantém acessível
            tabelaListarEventos.Columns["IdEvento"].Visible = false;
        }


        private void LabelInfo(string text)
        {
            lbInf.Text = $"O Campo {text} é obrigatório!";
            lbInf.ForeColor = Color.Red;
            lbInf.Visible = true;
        }

        private void Limpar()
        {
            txtNomeEventos.Clear();
            txtLocal.Clear();
            dataInicio.ResetText();
            dataFim.ResetText();
            txtCapacidade.Clear();
            cbtxtEvento.SelectedIndex = -1;
            cbtxtEstado.SelectedIndex = -1;
            lbInf.Visible = false;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCadastar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeEventos.Text)) { LabelInfo("Nome"); return; }
            if (string.IsNullOrWhiteSpace(txtLocal.Text)) { LabelInfo("O local"); return; }
            if (string.IsNullOrWhiteSpace(txtCapacidade.Text)) { LabelInfo("Capacidade"); return; }
            if (string.IsNullOrWhiteSpace(cbtxtEvento.Text)) { LabelInfo("Tipo de evento"); return; }
            if (string.IsNullOrWhiteSpace(cbtxtEstado.Text)) { LabelInfo("Selecione o estado"); return; }

            try
            {
                // Se veio da listagem com dados → ACTUALIZAR
                if (EventoParaEditar != null)
                {
                    Evento evento = new Evento()
                    {
                        IdEvento = EventoParaEditar.IdEvento,
                        Nome = txtNomeEventos.Text,
                        Local = txtLocal.Text,
                        DataInicio = dataInicio.Value,
                        DataFim = dataFim.Value,
                        Capacidade = Convert.ToInt32(txtCapacidade.Text),
                        TipoEvento = cbtxtEvento.Text,
                        Estado = cbtxtEstado.Text
                    };

                    bool resultado = EventoDal.Actualizar(evento);

                    if (resultado)
                    {
                        MessageBox.Show("Evento actualizado com sucesso!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar evento.");
                    }
                }
                else
                {
                    // Se abriu directo → INSERIR
                    Evento novoEvento = new Evento()
                    {
                        Nome = txtNomeEventos.Text,
                        Local = txtLocal.Text,
                        DataInicio = dataInicio.Value,
                        DataFim = dataFim.Value,
                        Capacidade = Convert.ToInt32(txtCapacidade.Text),
                        TipoEvento = cbtxtEvento.Text,
                        Estado = cbtxtEstado.Text
                    };

                    bool resultado = EventoDal.Inserir(novoEvento);

                    if (resultado)
                    {
                        MessageBox.Show("Evento cadastrado com sucesso!");
                        Limpar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar evento.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
        }

        private void btCancelar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click_1(object sender, EventArgs e)
        {
            Limpar();
        }

        private void btnCadastar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeEventos.Text))
            {
                LabelInfo("Nome");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLocal.Text))
            {
                LabelInfo("O local");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCapacidade.Text))
            {
                LabelInfo("Capacidade");
                return;
            }
            if (string.IsNullOrWhiteSpace(cbtxtEvento.Text))
            {
                LabelInfo("Tipo de evento");
                return;
            }
            if (string.IsNullOrWhiteSpace(cbtxtEstado.Text))
            {
                LabelInfo("Selecione o estado");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNomeEventos.Text)) { LabelInfo("Nome"); return; }
            if (string.IsNullOrWhiteSpace(txtLocal.Text)) { LabelInfo("O local"); return; }
            if (string.IsNullOrWhiteSpace(txtCapacidade.Text)) { LabelInfo("Capacidade"); return; }
            if (string.IsNullOrWhiteSpace(cbtxtEvento.Text)) { LabelInfo("Tipo de evento"); return; }
            if (string.IsNullOrWhiteSpace(cbtxtEstado.Text)) { LabelInfo("Selecione o estado"); return; }

            try
            {
                Evento novoEvento = new Evento()
                {
                    Nome = txtNomeEventos.Text,
                    Local = txtLocal.Text,
                    DataInicio = dataInicio.Value,
                    DataFim = dataFim.Value,
                    Capacidade = Convert.ToInt32(txtCapacidade.Text),
                    TipoEvento = cbtxtEvento.Text,
                    Estado = cbtxtEstado.Text
                };

                bool resultado = EventoDal.Inserir(novoEvento);

                if (resultado)
                {

                    MessageBox.Show("Evento cadastrado com sucesso!", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    Limpar();
                }
                else
                {

                    MessageBox.Show("Erro ao cadastrar evento!", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnNovaSessao_Click(object sender, EventArgs e)
        {
            if (tabelaListarEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um evento para criar uma sessão.");
                return;
            }

            DataGridViewRow linha = tabelaListarEventos.SelectedRows[0];


            if (linha.Cells["IdEvento"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione um evento válido.");
                return;
            }

            Evento evento = new Evento()
            {
                IdEvento = Convert.ToInt32(linha.Cells["IdEvento"].Value),
                Nome = linha.Cells["nome"].Value?.ToString() ?? "",
                Local = linha.Cells["local"].Value?.ToString() ?? ""
            };

            Frm_Sessao se = new Frm_Sessao();
            se.ShowDialog();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tabelaListarEventos.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um evento para actualizar.");
                    return;
                }

                DataGridViewRow linha = tabelaListarEventos.SelectedRows[0];

                if (linha.Cells["IdEvento"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um evento válido.");
                    return;
                }


                // Pega os dados da linha seleccionada
                Evento evento = new Evento()
                {
                    IdEvento = Convert.ToInt32(linha.Cells["IdEvento"].Value),
                    Nome = linha.Cells["nome"].Value.ToString(),
                    Local = linha.Cells["local"].Value.ToString(),
                    DataInicio = Convert.ToDateTime(linha.Cells["DataInicio"].Value),
                    DataFim = Convert.ToDateTime(linha.Cells["DataFim"].Value),
                    Capacidade = Convert.ToInt32(linha.Cells["Capacidade"].Value),
                    TipoEvento = linha.Cells["tipoevento"].Value.ToString(),
                    Estado = linha.Cells["estado"].Value.ToString()
                };

                // Abre o formulário e passa o evento
                Frm_Evento fv = new Frm_Evento();
                fv.EventoParaEditar = evento; // Envia os dados
                fv.ShowDialog();

                // Recarrega a tabela após fechar o formulário
                Carregar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (tabelaListarEventos.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um evento para eliminar.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este evento?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    // Agora funciona porque IdEvento está no SELECT
                    int idEvento = Convert.ToInt32(tabelaListarEventos.SelectedRows[0].Cells["IdEvento"].Value);

                    bool resultado = EventoDal.Eliminar(idEvento);

                    if (resultado)
                    {
                        MessageBox.Show("Evento eliminado com sucesso!");
                        Carregar(); // Recarrega a tabela
                    }
                    else
                    {
                        MessageBox.Show("Evento não encontrado.");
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
            tabelaListarEventos.DataSource = EventoDal.TodosEventos();

            tabelaListarEventos.Columns["IdEvento"].Visible = false;
        }

    }
}



