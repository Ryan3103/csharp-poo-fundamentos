Produto produto1 = new Produto("Teclado", 150);
Console.WriteLine($"Preço inicial: {produto1.Preco}");

produto1.AlterarPreco(200);
Console.WriteLine($"Alterar para 200: {produto1.Preco}");

produto1.AlterarPreco(-50);
Console.WriteLine($"Alterar para -50: {produto1.Preco}");