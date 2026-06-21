using System;
using System.Collections.Generic;
using System.Text;

namespace exame.Models
{

    public class Patrocinador
    {
        public int IdPatrocinador { get; set; }
        public string Nome { get; set; }
        public float ValorPatrocinio { get; set; }
        public string Beneficios { get; set; }

        public Patrocinador(int Idpatrocinador, string nome, float valorpatrocinio, string beneficios)
        {
            IdPatrocinador = Idpatrocinador;
            Nome = nome;
            ValorPatrocinio = valorpatrocinio;
            Beneficios = beneficios;
        }

        public Patrocinador()
        {
        }

        public override string ToString()
        {
            return $"Nome: {Nome}, ValorPatrocinio: {ValorPatrocinio},Beneficios : {Beneficios}";
        }

    }
}
