class Program
{
    public static void Main(string[] args)
    {
        Produto p1 = new Produto(1, "Headset", 200);
        DateTime data = new DateTime(2025, 11, 2);
        ProdutoPerecivel pp1 = new ProdutoPerecivel(2, "Mouse optico", 19.9, data);
        

        Console.WriteLine(p1.ToString());

        Console.WriteLine(pp1.ToString());
    }
}
