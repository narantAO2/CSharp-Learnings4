public class Pessoa
{
    string Nome{ get; set; }
    int Idade{ get; set; }

    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

    public virtual void Apresentar()
    {
        Console.WriteLine($"Olá{Nome} sua idade é {Idade}");
    }
}