using exame.Models;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms; 

namespace exame.Dal
{
    public class BilheteDal
    {
        public static string Inserir(Bilhete bilhete)
        {
            string info = string.Empty;
            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();
            try
            {
                string sql = @"
                            INSERT INTO bilhete (categoria, preco, dataCompra, estado, IdEvento, IdParticipante) 
                            VALUES (@categoria, @preco, @dataCompra, @estado, @IdEvento, @IdParticipante);";

                using var comando = new MySqlCommand(sql, conexao);

                comando.Parameters.AddWithValue("@categoria", bilhete.Categoria);
                comando.Parameters.AddWithValue("@preco", bilhete.Preco);
                comando.Parameters.AddWithValue("@dataCompra", bilhete.DataCompra);
                comando.Parameters.AddWithValue("@estado", bilhete.Estado);
                comando.Parameters.AddWithValue("@IdEvento", bilhete.IdEvento);
                comando.Parameters.AddWithValue("@IdParticipante", bilhete.IdParticipante);

                comando.ExecuteNonQuery();

                info = "Bilhete Inserido!";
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

        public static DataTable TodosBilhetes()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                    SELECT 
                    b.IdBilhete AS ID,

                    p.nome AS Participante,
                    p.email,
                    p.telefone,

                    b.categoria AS Area,
                    b.preco,
                    b.dataCompra,
                    b.estado AS EstadoBilhete,

                    e.nome AS Evento, 
                    e.local,
                    e.dataInicio,
                    e.dataFim,
                    e.capacidade,
                    e.tipoEvento,
                    e.estado AS EstadoEvento

                    FROM Bilhete b
                    INNER JOIN Evento e ON b.IdEvento = e.IdEvento
                    INNER JOIN Participante p ON b.IdParticipante = p.IdParticipante;";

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

        public static bool Eliminar(int idBilhete)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM bilhete WHERE IdBilhete = @IdBilhete";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdBilhete", idBilhete);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        
        public static bool Actualizar(Bilhete bilhete)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "UPDATE bilhete SET " +
                               "categoria = @categoria, " +
                               "preco = @preco, " +
                               "dataCompra = @dataCompra, " +
                               "estado = @estado, " +
                               "IdEvento = @IdEvento, " +
                               "IdParticipante = @IdParticipante " +
                               "WHERE IdBilhete = @IdBilhete";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdBilhete", bilhete.IdBilhete);
            cmd.Parameters.AddWithValue("@categoria", bilhete.Categoria);
            cmd.Parameters.AddWithValue("@preco", bilhete.Preco);
            cmd.Parameters.AddWithValue("@dataCompra", bilhete.DataCompra);
            cmd.Parameters.AddWithValue("@estado", bilhete.Estado);
            cmd.Parameters.AddWithValue("@IdEvento", bilhete.IdEvento);
            cmd.Parameters.AddWithValue("@IdParticipante", bilhete.IdParticipante);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static DataTable TodosBilhetesRelatorio()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
            SELECT 
                b.IdBilhete AS ID,
                p.nome AS Participante,
                b.categoria AS Categoria,
                b.preco AS Preço,
                b.dataCompra AS DataCompra,
                b.estado AS Estado,
                e.nome AS Evento

            FROM Bilhete b
            INNER JOIN Evento e ON b.IdEvento = e.IdEvento
            INNER JOIN Participante p ON b.IdParticipante = p.IdParticipante;";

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
    }
}