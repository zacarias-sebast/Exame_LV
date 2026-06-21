using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace exame.Models
{
    public class Bilhete
    {
        public int IdBilhete { get; set; }
        public string Categoria { get; set; }
        public float Preco {  get; set; } 
        public DateTime DataCompra {  get; set; }
        public string Estado { get; set; }
        public int IdEvento { get; set; }
        public int IdParticipante { get; set; }

        public Bilhete(int idbilhete, string categoria, float preco, DateTime datacompra, string estado, int Idevento, int Idparticipante)
        {
            Categoria = categoria;
            Preco = preco;
            DataCompra = datacompra;
            Estado = estado;
            IdEvento = Idevento;
            IdParticipante = Idparticipante;

        }

        public Bilhete()
        {
        }
    }
}
