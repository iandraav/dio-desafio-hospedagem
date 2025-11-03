# Desafio de Fundamentos .NET - Sistema de Hospedagem

Este projeto foi desenvolvido como parte do desafio de fundamentos do Bootcamp "Avanade - Back-end com .NET e IA" da DIO.

O objetivo foi construir uma aplicação de console (usando C# e .NET 8) para simular um sistema de reserva de hotel. A aplicação utiliza conceitos fundamentais de Programação Orientada a Objetos (POO) para modelar as entidades Hóspede (`Pessoa`), `Suite` e `Reserva`.

## Tecnologias Utilizadas

* **.NET 8 (C#)**
* **Programação Orientada a Objetos (POO):** Classes, Propriedades, Métodos, Construtores, Encapsulamento (Listas privadas), List<T>.
* **Tratamento de Exceções:** Uso de `try/catch` e `throw new Exception` para validar regras de negócio (como a capacidade da suíte).

## Funcionalidades Implementadas

O sistema é composto por três classes principais:

1.  **Pessoa:** Representa os hóspedes.
2.  **Suite:** Representa o quarto, com propriedades para `TipoSuite`, `Capacidade` e `ValorDiaria`.
3.  **Reserva:** Classe central que relaciona a `Suite` com uma `List<Pessoa>` (hóspedes) e os `DiasReservados`.

### Regras de Negócio Implementadas:

* **Validação de Capacidade:** O método `CadastrarHospedes` lança uma `Exception` se o número de hóspedes for maior que a `Capacidade` da suíte.
* **Cálculo de Desconto:** O método `CalcularValorDiaria` aplica um desconto de 10% no valor total caso a reserva seja para mais de 10 dias.

## Como Executar o Projeto

1.  Clone este repositório.
2.  Abra um terminal na pasta raiz do projeto (`DesafioHospedagem`).
3.  Execute o comando:
    ```bash
    dotnet run
    ```
4.  O programa executará automaticamente os testes definidos no `Program.cs`, demonstrando:
    * Um cálculo de reserva padrão (10 dias).
    * Um cálculo de reserva com desconto (15 dias).
    * Um teste de falha ao exceder a capacidade da suíte.