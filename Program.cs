using DesafioHospedagem.Models; // Importa as nossas classes
using System;
using System.Collections.Generic;

Console.OutputEncoding = System.Text.Encoding.UTF8; // Para R$

// Cria os modelos de hóspedes e cadastra na lista de hóspedes
List<Pessoa> hospedes = new List<Pessoa>();

Pessoa p1 = new Pessoa(nome: "Hóspede", sobrenome: "1");
Pessoa p2 = new Pessoa(nome: "Hóspede", sobrenome: "2");

hospedes.Add(p1);
hospedes.Add(p2);

// Cria a suíte
Suite suite = new Suite(tipoSuite: "Premium", capacidade: 2, valorDiaria: 30);

// Cria uma nova reserva (10 dias, sem desconto)
Reserva reserva = new Reserva(diasReservados: 10);
reserva.CadastrarSuite(suite);

try
{
    // Tenta cadastrar os hóspedes
    reserva.CadastrarHospedes(hospedes);

    // Exibe a quantidade de hóspedes e o valor da diária (10 * 30 = 300)
    Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
    // :C formata para moeda (R$)
    Console.WriteLine($"Valor diária (10 dias): {reserva.CalcularValorDiaria():C}");
}
catch (Exception ex)
{
     Console.WriteLine($"Erro ao cadastrar hóspedes: {ex.Message}");
}

// ----- Teste com Desconto -----
Console.WriteLine("\n--- Teste com Desconto (15 dias) ---");

Reserva reservaComDesconto = new Reserva(diasReservados: 15); // 15 dias, COM desconto
reservaComDesconto.CadastrarSuite(suite); // Usa a mesma suíte

try
{
    reservaComDesconto.CadastrarHospedes(hospedes); // Usa os mesmos hóspedes

    // Exibe a quantidade de hóspedes e o valor da diária
    // 15 * 30 = 450. 10% de 450 = 45. Valor final = 405
    Console.WriteLine($"Hóspedes: {reservaComDesconto.ObterQuantidadeHospedes()}");
    Console.WriteLine($"Valor diária (15 dias): {reservaComDesconto.CalcularValorDiaria():C}"); 
}
catch (Exception ex)
{
     Console.WriteLine($"Erro ao cadastrar hóspedes: {ex.Message}");
}

// ----- Teste de Exceção (Capacidade) -----
Console.WriteLine("\n--- Teste de Exceção (Capacidade Excedida) ---");
hospedes.Add(new Pessoa(nome: "Hóspede", sobrenome: "3")); // Adiciona um 3º hóspede

Reserva reservaFalha = new Reserva(diasReservados: 5);
reservaFalha.CadastrarSuite(suite); // A suíte só tem capacidade 2

try
{
    // Esta linha DEVE falhar e lançar uma exceção
    reservaFalha.CadastrarHospedes(hospedes); 
    Console.WriteLine("ERRO: O sistema não detectou a capacidade excedida.");
}
catch (Exception ex)
{
     Console.WriteLine($"Teste de capacidade bem-sucedido: {ex.Message}");
}