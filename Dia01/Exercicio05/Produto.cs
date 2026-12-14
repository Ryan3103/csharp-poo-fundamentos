class Produto
{
    public string Nome { get; private set; }
    public double Preco { get; private set; }

    public Produto(string nome, double preco)
    {
        Nome = nome;
        Preco = preco;
    }

    public void AlterarPreco(double novoPreco)
    {
        if (novoPreco > 0)
        {
            Preco = novoPreco;
        }
    }
}