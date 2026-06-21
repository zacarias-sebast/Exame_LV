using exame.Models;
using MySqlConnector;
using System.Data;

namespace exame.Dal
{
    internal static class EventoDal
    {

        public static bool Inserir(Evento e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "INSERT INTO evento (nome, local, DataInicio, DataFim, Capacidade, tipoevento, estado) " +
                               "VALUES (@nome, @local, @DataInicio, @DataFim, @Capacidade, @tipoevento, @estado)";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@local", e.Local);
            cmd.Parameters.AddWithValue("@DataInicio", e.DataInicio);
            cmd.Parameters.AddWithValue("@DataFim", e.DataFim);
            cmd.Parameters.AddWithValue("@Capacidade", e.Capacidade);
            cmd.Parameters.AddWithValue("@tipoevento", e.TipoEvento);
            cmd.Parameters.AddWithValue("@estado", e.Estado);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
        public static DataTable TodosEventos()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
             SELECT IdEvento, nome, local, DataInicio,
             DataFim, Capacidade, tipoevento,
             estado FROM evento;";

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

        public static bool Actualizar(Evento e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "UPDATE evento SET nome=@nome," +
                " local=@local," +
                " DataInicio=@DataInicio," +
                " DataFim=@DataFim," +
                " Capacidade=@Capacidade," +
                " tipoevento=@tipoevento," +
                " estado=@estado WHERE IdEvento=@IdEvento;";

            using var cmd = new MySqlCommand(sql, con);
           
            cmd.Parameters.AddWithValue("@IdEvento", e.IdEvento);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@local", e.Local);
            cmd.Parameters.AddWithValue("@DataInicio", e.DataInicio);
            cmd.Parameters.AddWithValue("@DataFim", e.DataFim);
            cmd.Parameters.AddWithValue("@Capacidade", e.Capacidade);
            cmd.Parameters.AddWithValue("@tipoevento", e.TipoEvento);
            cmd.Parameters.AddWithValue("@estado", e.Estado);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
        public static bool Eliminar(int idEvento)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

           
            const string sqlSessoes = "DELETE FROM sessao WHERE IdEvento = @IdEvento";
            using (var cmdSessoes = new MySqlCommand(sqlSessoes, con))
            {
                cmdSessoes.Parameters.AddWithValue("@IdEvento", idEvento);
                cmdSessoes.ExecuteNonQuery();
            }

            const string sql = "DELETE FROM evento WHERE IdEvento = @IdEvento";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdEvento", idEvento);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}