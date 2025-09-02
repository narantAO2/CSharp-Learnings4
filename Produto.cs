public class Produto
{
    private int Id { get; set; }
    private string Nome { get; set; }
    private double PrecoBase { get; set; }

    public Produto(){}    

    public Produto(int id, string nome, double precoBase)
    {
        Id = id;
        Nome = nome;
        PrecoBase = precoBase;
    }

    public double PrecoFinal(double descontoPercentual)
    {
        return PrecoBase - (PrecoBase * (descontoPercentual / 100));
    }

    public override string ToString()
    {
        return $"Id: {Id} Nome: {Nome} R$: {PrecoBase:F2}";
    }

}