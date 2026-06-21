using System;
using System.Collections.Generic;
using System.Text;

namespace exame.Models
{
    public class Evento
    {   
            public int IdEvento { get; set; }
            public string Nome { get; set; }
            public string Local { get; set; }
            public DateTime DataInicio { get; set; }
            public DateTime DataFim { get; set; }
            public int Capacidade { get; set; }
            public string TipoEvento {  get; set; }
            public string Estado { get; set; }

        public Evento(int Idevento, string nome, string local, DateTime dataInicio, DateTime dataFim, int capacidade, string tipoEvento, string estado)
            {
            IdEvento = Idevento;
            Nome = nome;
            Local = local;
            DataInicio = dataInicio;
            DataFim = dataFim;
            Capacidade = capacidade;
            TipoEvento = tipoEvento;
            Estado = estado;
            }

        public Evento()
        {
        }

        public override string ToString()
            {
                return base.ToString() + $"Nome: {Nome},  Local: {Local}, DataInicio: {DataInicio},  DataFim: {DataFim},  Capacidade: {Capacidade},   TipoEvento: {TipoEvento},Estado{Estado}";
            }

        internal string EliminarEvento(int id)
        {
            throw new NotImplementedException();
        }

        internal object? TodosEventos()
        {
            throw new NotImplementedException();
        }
    }
}
