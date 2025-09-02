public class Cliente : Pessoa
{
    string categoria { get; set; }

    public Cliente(string nome, int idade, string categoria) : base(nome, idade)
    {
        Categoria = categoria;
    }

    public override void Apresentar()
    {
        base.Apresentar();
        Console.WriteLine("Sua categoria de cliente é: " + categoria);
    }
}