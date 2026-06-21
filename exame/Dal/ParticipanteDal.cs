using exame.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.NetworkInformation;
using System.Text;

namespace exame.Dal
{
    internal static class ParticipanteDal
    {
        public static bool Inserir(Partrocinador e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "INSERT INTO participante (nome, email, telefone) " +
                               "VALUES (@nome, @email, @telefone)";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@email", e.Email);
            cmd.Parameters.AddWithValue("@telefone", e.Telefone);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static DataTable TodosParticipante()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
                string sql = "SELECT IdParticipante, nome, email, telefone FROM participante";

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

        public static bool Eliminar(int idParticipante)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

           
            const string sql = "DELETE FROM participante WHERE IdParticipante = @IdParticipante";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdParticipante", idParticipante);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static bool Actualizar(Partrocinador e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

           
            const string sql = "UPDATE participante SET nome=@nome, " +
                               "email=@email, " +
                               "telefone=@telefone " +
                               "WHERE IdParticipante=@IdParticipante";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdParticipante", e.IdParticipante);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@email", e.Email);
            cmd.Parameters.AddWithValue("@telefone", e.Telefone);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}