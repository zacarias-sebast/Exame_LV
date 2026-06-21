using exame.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace exame.Dal
{
    internal static class UsuarioDal
    {
        public static bool Inserir(Usuario e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "INSERT INTO usuario (nome, senha) " +
                                "VALUES (@nome, @senha)";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@senha", e.Senha);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static DataTable TodosUsuario()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoDal.ObterConexao();
            conexao.Open();

            try
            {
                string sql = "SELECT id, nome, senha FROM usuario";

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

        public static bool Eliminar(int id)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM usuario WHERE id = @id";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            int linhasAfectadas = cmd.ExecuteNonQuery();

            return linhasAfectadas > 0;
        }

        public static bool Actualizar(Usuario e)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "UPDATE usuario SET nome=@nome," +
                " senha=@senha WHERE id=@id;";

            using var cmd = new MySqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@id", e.Id);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@senha", e.Senha);
            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static Usuario Autenticar(string nome, string senha)
        {
            using var con = ConexaoDal.ObterConexao();
            con.Open();

            const string sql = "SELECT id, nome, senha FROM usuario " +
                                "WHERE nome = @nome AND senha = @senha";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", nome);
            cmd.Parameters.AddWithValue("@senha", senha);

            using var leitor = cmd.ExecuteReader();

            if (leitor.Read())
            {
                return new Usuario(
                    Convert.ToInt32(leitor["id"]),
                    leitor["nome"]?.ToString() ?? "",
                    leitor["senha"]?.ToString() ?? ""
                );
            }

            return null;
        }
    }
}