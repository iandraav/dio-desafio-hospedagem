namespace DesafioHospedagem.Models
{
    // Representa o Quarto do Hotel
    public class Suite
    {
        // Construtor padrão
        public Suite() { }

        // Construtor que recebe os parâmetros
        public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
        {
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }

        public string TipoSuite { get; set; }
        public int Capacidade { get; set; }
        public decimal ValorDiaria { get; set; }
    }
}