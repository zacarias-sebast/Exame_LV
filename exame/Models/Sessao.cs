using System;
using System.Collections.Generic;
using System.Text;

namespace exame.Models
{
    public class Sessao
    {
        public int IdSessao { get; set; }
        public string Título { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFim { get; set; }
        public string Sala { get; set; }
        public int IdEvento { get; set; }

        public Sessao(int idSessao, int titulo, DateTime horaInicio, DateTime horaFim, string sala, int idEvento)
        {
            IdSessao = idSessao;
            titulo = titulo;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
            Sala = sala;
            idEvento = idEvento;
        }

        public Sessao()
        {
        }

        public override string ToString()
        {
            return $"Sessão: {Título}, Início: {HoraInicio}, Fim: {HoraFim}, Sala: {Sala}, Evento ID: {IdEvento}";
        }

    }

}
