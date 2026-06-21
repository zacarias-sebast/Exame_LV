using System;
using System.Collections.Generic;
using System.Text;

namespace exame.Models
{
    public class Partrocinador
    {
        public int IdParticipante { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
    
         public Partrocinador(int Idparticipante, string nome, string email, string telefone)
        {
            IdParticipante = Idparticipante;
            Nome = nome;
            Email = email;
            Telefone = telefone;
        }

        public Partrocinador()
        {
        }

        public Partrocinador(int Idparticipante, string nome, string email, string telefone, string bilhete) : this(Idparticipante, nome, email, telefone)
        {
        }

        public override string ToString()
        {
            return $"Nome: {Nome}, Email: {Email},Telefone : {Telefone}";
        }
    }
}
