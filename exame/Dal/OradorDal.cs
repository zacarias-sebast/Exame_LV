using exame.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace exame.Dal
{
    internal static class OradorDal
    {
        public static bool Inserir(Orador e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "INSERT INTO Orador (nome, email, telefone, especialidade) " +
                               "VALUES (@nome, @email, @telefone, @especialidade)";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@email", e.Email);
            cmd.Parameters.AddWithValue("@telefone", e.Telefone);
            cmd.Parameters.AddWithValue("@especialidade", e.Especialidade);
           

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
        public static DataTable TodosOrador()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
               
                string sql = "SELECT IdOrador, nome, email, telefone, especialidade FROM orador";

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

        public static bool Eliminar(int idOrador)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM Orador WHERE IdOrador = @IdOrador";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdOrador", idOrador);

            int linhasAfectadas = cmd.ExecuteNonQuery();

            return linhasAfectadas > 0;
        }
        public static bool Actualizar(Orador e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "UPDATE Orador SET nome=@nome," +
                " email=@email," +
                " telefone=@telefone," +
                " especialidade=@especialidade WHERE IdOrador=@IdOrador;";
           

            using var cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@IdEvento", e.IdOrador);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@email", e.Email);
            cmd.Parameters.AddWithValue("@telefone", e.Telefone);
            cmd.Parameters.AddWithValue("@especialidade", e.Especialidade);
          

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}
