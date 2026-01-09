using System;
using System.Collections.Generic;
using System.Text;

namespace SimuladorAtendimento.Core
{
    internal class Cliente
    {
        public string Nome { get; private set; }
        public DateTime HorarioChegada { get; private set; }

        public Cliente(string nome, DateTime horarioChegada)
        {
            Nome = nome;
            HorarioChegada = horarioChegada;
        }

        override public string ToString()
        {
            return $"Nome: {Nome}, Horário de chegada: {HorarioChegada}";
        }
    }
}
