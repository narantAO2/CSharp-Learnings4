public class ProdutoPerecivel : Produto
{
    DateTime DataValidade { get; set; }

    public ProdutoPerecivel() { }

    public ProdutoPerecivel(int id, string nome, double precoBase, DateTime dataValidade) : base(id, nome, precoBase)
    {
        DataValidade = dataValidade;
    }

    public double PrecoFinal(double descontoPercentual)
    {
        double preco = base.PrecoFinal(descontoPercentual);
        DateTime hoje = new DateTime(2025, 09, 02);
        TimeSpan diff = DataValidade - hoje;
        if (diff.TotalDays <= 3)
        {
            preco = preco * 0.8;
        }
        return preco;
    }

    public override string ToString()
    {
        double preco = PrecoFinal(5);
        return base.ToString() + $" - perecivel - Validade{DataValidade:dd-mm-yyyy}: R${base.PrecoFinal:F2}";
    }

}