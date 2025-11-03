namespace DesafioHospedagem.Models
{
    // Representa o Hóspede
    public class Pessoa
    {
        // Construtor padrão
        public Pessoa() { }

        // Construtor que recebe nome e sobrenome
        public Pessoa(string nome, string sobrenome)
        {
            Nome = nome;
            Sobrenome = sobrenome;
        }

        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        
        // Propriedade "somente leitura" (apenas GET) que retorna o nome completo
        public string NomeCompleto => $"{Nome} {Sobrenome}".ToUpper();
    }
}