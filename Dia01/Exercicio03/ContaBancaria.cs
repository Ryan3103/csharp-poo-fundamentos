class ContaBancaria
{
    public string Titular {get; private set;}
    public double Saldo {get; private set;}

    public ContaBancaria(string titular, double saldo)
    {
        Titular = titular;
        Saldo = saldo;
    }
}