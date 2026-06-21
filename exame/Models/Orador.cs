using System;
using System.Collections.Generic;
using System.Text;

namespace exame.Models
{
    public class Orador
    {     
        public int IdOrador { get; set; }
        public string Nome { get; set; }
        public string Email  { get; set; }
        public string Telefone { get; set; }
        public string Especialidade { get; set; }

         public Orador(int idorador, string nome, string email, string telefone, string especialidade )
        {
            IdOrador = idorador;
            Nome = nome;
            Email = email;
            Telefone = telefone;
            Especialidade = especialidade;
        }

        public Orador()
        {
        }

        public override string ToString()
        {
            return $"Nome: {Nome}, Email: {Email},Telefone: {Telefone},Especialidade: {Especialidade}  ";
        }
    }
}
