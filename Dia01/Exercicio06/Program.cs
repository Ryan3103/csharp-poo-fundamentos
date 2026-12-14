ContaBancaria conta = new ContaBancaria("Ryan", 500);
Console.WriteLine($"Valor inicial: R${conta.Saldo}");

conta.Depositar(200);
Console.WriteLine($"Depositar R$200: R${conta.Saldo}");

conta.Sacar(100);
Console.WriteLine($"Tente sacar R$100: R${conta.Saldo}");

conta.Sacar(1000);
Console.WriteLine($"Tente sacar R$1.000: R${conta.Saldo}");