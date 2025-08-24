namespace CriandoApiPost.Domain
{
    public class Cliente
    {
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public int? Idade { get; set; }

        public Cliente() { }
        public Cliente(string nome, string cpf, int? idade)
        {
            Nome = nome;
            Cpf = cpf;
            Idade = idade;
        }
    }
}
