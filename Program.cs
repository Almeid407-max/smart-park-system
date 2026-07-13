using System;
using System.Collections.Generic;

namespace GestaoEstacionamento
{
    // --- 1. CLASSES E INTERFACES ---
    public interface IServicoAdicional { string Descricao { get; } double CalcularPreco(); void ExecutarServico(Veiculo veiculo); }

    public abstract class Veiculo {
        public string Placa { get; protected set; }
        public string Marca { get; protected set; }
        public string Modelo { get; protected set; }
        public DateTime HorarioEntrada { get; set; }
        public DateTime HorarioSaida { get; set; }
        public List<IServicoAdicional> ServicosContratados { get; private set; } = new List<IServicoAdicional>();
        public Veiculo(string p, string m, string mo, DateTime e) { Placa = p; Marca = m; Modelo = mo; HorarioEntrada = e; }
        public void AdicionarServico(IServicoAdicional s) { ServicosContratados.Add(s); s.ExecutarServico(this); }
        public virtual double CalcularCobrancaTotal() {
            double cS = 0; foreach (var s in ServicosContratados) cS += s.CalcularPreco();
            return CalcularCobranca() + cS;
        }
        public abstract double CalcularCobranca();
    }

    public class Carro : Veiculo {
        public Carro(string p, string m, string mo, DateTime e) : base(p, m, mo, e) { }
        public override double CalcularCobranca() {
            int h = (int)Math.Ceiling((HorarioSaida - HorarioEntrada).TotalHours);
            return h <= 0 ? 0 : 12.00 + (Math.Max(0, h - 1) * 3.00);
        }
    }

    public class ServicoLavagem : IServicoAdicional {
        public string Descricao => "Lavagem Ecológica Simples";
        public double CalcularPreco() => 35.00;
        public void ExecutarServico(Veiculo v) => Console.WriteLine($"[SERVIÇO] Executando '{Descricao}' na placa {v.Placa}...");
    }

    public class ServicoCargaEletrica : IServicoAdicional {
        private int _kwh;
        public string Descricao => "Recarga de Bateria Elétrica";
        public ServicoCargaEletrica(int kwh) => _kwh = kwh;
        public double CalcularPreco() => _kwh * 2.50;
        public void ExecutarServico(Veiculo v) => Console.WriteLine($"[SERVIÇO] Carregando bateria da placa {v.Placa} ({_kwh} kWh)...");
    }

    // --- 2. CLASSE PROGRAM (A ATIVIDADE 7 PEDE MÉTODOS) ---
    class Program
    {
        static void Main(string[] args)
        {
            ExecutarSimulacao();
        }

        static void ExecutarSimulacao()
        {
            Console.WriteLine("=== SISTEMA DE ESTACIONAMENTO COM SERVIÇOS VIP ===\n");

            Carro meuCarro = new Carro("VIP-2026", "Audi", "e-tron", DateTime.Now.Date.AddHours(10));
            
            // Métodos criados para atender a Atividade 7
            AdicionarServicosAoVeiculo(meuCarro);
            
            meuCarro.HorarioSaida = DateTime.Now.Date.AddHours(14);
            ExibirFechamento(meuCarro, meuCarro.CalcularCobrancaTotal());
        }

        static void AdicionarServicosAoVeiculo(Carro carro)
        {
            Console.WriteLine("--- Contratando Serviços Extras ---");
            carro.AdicionarServico(new ServicoLavagem());
            carro.AdicionarServico(new ServicoCargaEletrica(40));
        }

        static void ExibirFechamento(Carro carro, double total)
        {
            Console.WriteLine("\n--- FECHAMENTO DA CONTA ---");
            Console.WriteLine($"Veículo: {carro.Marca} {carro.Modelo} | Placa: {carro.Placa}");
            Console.WriteLine($"Total Geral a Pagar: {total:C}");
        }
    }
}