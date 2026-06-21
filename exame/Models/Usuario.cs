using System;
using System.Collections.Generic;
using System.Text;

namespace exame.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Senha { get; set; }

        public Usuario(int id, string nome, string senha)
        {
            Id = id;
            Nome = nome;
            Senha = senha;
        }

        public Usuario()
        {
        }

        public override string ToString()
        {
            return base.ToString() + $"Nome: {Nome}";
        }
    }
}