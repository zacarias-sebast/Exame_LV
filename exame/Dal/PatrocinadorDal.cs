using exame.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace exame.Dal
{
    internal  static class PatrocinadorDal
    {
        public static bool Inserir(Patrocinador e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "INSERT INTO Patrocinador (nome, valorPatrocinio, beneficios) " +
                               "VALUES (@nome, @valorPatrocinio, @beneficios)";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@valorPatrocinio", e.ValorPatrocinio);
            cmd.Parameters.AddWithValue("@beneficios", e.Beneficios);



            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
        public static DataTable TodosPatrocinador()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
                string sql = " SELECT  IdPatrocinador, nome, valorPatrocinio, beneficios FROM Patrocinador";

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

        public static bool Eliminar(int idPatrocinador)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM Patrocinador WHERE IdPatrocinador = @IdPatrocinador";
           
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdPatrocinador", idPatrocinador);

            int linhasAfectadas = cmd.ExecuteNonQuery();

            return linhasAfectadas > 0;
        }

        public static bool Actualizar(Patrocinador e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "UPDATE Patrocinador SET nome=@nome," +
                " valorPatrocinio=@valorPatrocinio," +
                " beneficios=@beneficios WHERE IdPatrocinador=@IdPatrocinador;";


            using var cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@idPatrocinador", e.IdPatrocinador);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@valorPatrocinio", e.ValorPatrocinio);
            cmd.Parameters.AddWithValue("@beneficios", e.Beneficios);
            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }

}



