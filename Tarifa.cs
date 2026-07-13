using System;

namespace GestaoEstacionamento
{    public class Tarifa
    {
        private double _valorPrimeiraHora;
        private double _valorHoraAdicional;

        public string TipoVeiculo { get; private set; }
        public double ValorPrimeiraHora
        {
            get => _valorPrimeiraHora;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("O valor da primeira hora deve ser maior que zero.");
                _valorPrimeiraHora = value;
            }
        }

        public double ValorHoraAdicional
        {
            get => _valorHoraAdicional;
            set
            {
                if (value < 0)
                    throw new ArgumentException("O valor da hora adicional não pode ser negativo.");
                _valorHoraAdicional = value;
            }
        }
        public Tarifa(string tipoVeiculo, double primeiraHora, double horaAdicional)
        {
            TipoVeiculo = tipoVeiculo;
            ValorPrimeiraHora = primeiraHora;   // Passa pela validação do set
            ValorHoraAdicional = horaAdicional; // Passa pela validação do set
        }
    }
}