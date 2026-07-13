using System;
using System.Collections.Generic;

namespace GestaoEstacionamento
{
    public class GerenciadorTarifas
    {
        private List<Tarifa> _tabelaTarifas = new List<Tarifa>();
        public void CadastrarTarifa(Tarifa novaTarifa)
        {
            _tabelaTarifas.Add(novaTarifa);
            Console.WriteLine($"[SISTEMA] Nova tabela de preço cadastrada para: {novaTarifa.TipoVeiculo}");
        }
        public void ExibirTabelaPrecos()
        {
            Console.WriteLine("\n=========================================");
            Console.WriteLine("          TABELA VIGENTE DE TARIFAS      ");
            Console.WriteLine("=========================================");
            
            foreach (var tarifa in _tabelaTarifas)
            {
                Console.WriteLine($"Tipo: {tarifa.TipoVeiculo} | 1ª Hora: {tarifa.ValorPrimeiraHora:C} | Adicional: {tarifa.ValorHoraAdicional:C}");
            }
            Console.WriteLine("=========================================\n");
        }
    }
}