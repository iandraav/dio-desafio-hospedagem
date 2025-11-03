using System;
using System.Collections.Generic; // Para usar a List<>
using System.Linq; // Para usar o .Count

namespace DesafioHospedagem.Models
{
    // Representa a Reserva
    public class Reserva
    {
        // Propriedades da Reserva
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        // Construtor padrão
        public Reserva() { }

        // Construtor que já define os dias
        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
            // É importante inicializar a lista!
            Hospedes = new List<Pessoa>(); 
        }

        // Método para adicionar a suíte
        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        // Método para adicionar os hóspedes
        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            // Verifica se a capacidade da suíte é maior ou igual ao número de hóspedes
            if (Suite != null && Suite.Capacidade >= hospedes.Count)
            {
                Hospedes = hospedes;
            }
            else
            {
                // Lança uma exceção (throw) se a capacidade for excedida
                throw new Exception("Capacidade da suíte é menor que o número de hóspedes.");
            }
        }

        // Método que retorna a quantidade de hóspedes
        public int ObterQuantidadeHospedes()
        {
            return Hospedes.Count;
        }

        // Método que calcula o valor total da diária
        public decimal CalcularValorDiaria()
        {
            // Calcula o valor base
            decimal valor = DiasReservados * Suite.ValorDiaria;

            // Verifica se os dias reservados são maiores que 10 para aplicar o desconto
            if (DiasReservados > 10)
            {
                // Aplica 10% de desconto (multiplica por 0.90)
                decimal desconto = valor * 0.10m;
                valor = valor - desconto;
            }

            return valor;
        }
    }
}