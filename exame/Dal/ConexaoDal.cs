using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;


namespace exame.Dal
{
   public class ConexaoDal
    {
       private const string StringLigacao =
        "Server=localhost;" +
        "Port=3306;" +
        "Database=gestao_eventos;" +
        "Uid=root;" +
        "Pwd=;";
            public static MySqlConnection ObterConexao() => new MySqlConnection(StringLigacao);
    }
}
