using System;
using System.Collections.Generic;
using System.Text;

namespace SimuladorAtendimento.Core
{
    internal class Fila
    {
        public int TamanhoMaximo { get; }
        private Cliente[] Clientes { get; }
        private int Inicio { get; set; }
        private int Fim { get; set; }
        private int TamanhoAtual { get; set; }

        public Fila(int tamanhoMaximo)
        {
            if (tamanhoMaximo <= 0)
                throw new ArgumentException("Tamanho deve ser maior que zero.", nameof(tamanhoMaximo));

            TamanhoMaximo = tamanhoMaximo;
            Clientes = new Cliente[TamanhoMaximo];
            Inicio = 0;
            Fim = 0;
            TamanhoAtual = 0;
        }

        public void EntrarNaFila(Cliente cliente) // Enqueue
        {
            if (cliente == null || TamanhoAtual >= TamanhoMaximo)
            {
                Console.WriteLine("Cliente nulo não pode entrar na fila.");
                return;
            }
            
            bool nomeInvalido = string.IsNullOrWhiteSpace(cliente.Nome);
            bool horarioInvalido = cliente.HorarioChegada == default;

            if (nomeInvalido || horarioInvalido)
            {
                Console.WriteLine("Cliente com dados inválidos não pode entrar na fila.");
                return;
            }

            Console.WriteLine($"Cliente {cliente.Nome} entrou no final da fila");
            Clientes[Fim] = cliente;
            Fim = (Fim + 1) % TamanhoMaximo;
            TamanhoAtual++;
        }
        
        public Cliente? ChamarProximo() // Dequeue
        {
            if (EstaVazia())
            {
                return null;
            }

            Cliente c = Clientes[Inicio];
            
            Console.WriteLine($"Cliente {c.Nome} foi chamado e saiu da fila"); 
            Clientes[Inicio] = null;
            Inicio = (Inicio + 1) % TamanhoMaximo;
            TamanhoAtual--;

            return c;
        }

        public Cliente? VerProximo()
        {
            return Clientes[Inicio];
        }

        public int Tamanho()
        {
            return TamanhoAtual;
        }

        public bool EstaVazia()
        {
            return TamanhoAtual == 0;
        }

        override public string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Fila internamente: [");
            for (int i = 0; i < TamanhoMaximo; i++)
            {
                if (Clientes[i] == null)
                {
                    sb.Append("[ ]");
                }
                else
                {
                    sb.Append($"[ {Clientes[i].Nome} ]");
                }
                if (i < TamanhoMaximo - 1)
                {
                    sb.Append(", ");
                }
            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}
