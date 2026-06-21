using exame.Models;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace exame.Dal
{
    public class SessaoDal
    {
        public static string Inserir(Sessao sessao)
        {
            string info = string.Empty;
            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();
            try
            {
                string sql = @"
                            INSERT INTO Sessao (Titulo, HoraInicio, HoraFim, Sala, IdEvento) 
                            VALUES (@Titulo, @HoraInicio, @HoraFim, @Sala, @IdEvento);";

                using var comando = new MySqlCommand(sql, conexao);

                comando.Parameters.AddWithValue("@Titulo", sessao.Título);
                comando.Parameters.AddWithValue("@HoraInicio", sessao.HoraInicio);
                comando.Parameters.AddWithValue("@HoraFim", sessao.HoraFim);
                comando.Parameters.AddWithValue("@Sala", sessao.Sala);
                comando.Parameters.AddWithValue("@IdEvento", sessao.IdEvento);

                comando.ExecuteNonQuery();

                info = "Sessao Inserida!";
            }
            catch (Exception ex)
            {
                info = "Ocorreu um Erro!" + "\n" + ex.Message;
            }
            finally
            {
                conexao.Close();
            }

            return info;
        }

        public static DataTable TodosSessao()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                     SELECT s.IdSessao AS ID, s.Titulo AS Sessao, s.HoraInicio, s.HoraFim, s.Sala,
                      e.nome, e.Local, e.capacidade, e.tipoEvento, e.estado
                     FROM Sessao s INNER JOIN evento e ON s.IdEvento = e.idEvento;";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, conexao);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Deu Um erro!" + ex.Message);
            }
            finally
            {
                conexao.Close();
            }
            return dt;
        }
        public static bool Eliminar(int idSessao)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM Sessao WHERE IdSessao = @IdSessao";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdSessao", idSessao);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}