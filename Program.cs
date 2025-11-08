decimal valorCompra, valorPago, valorTroco;

Console.Write("Digite o valor da compra: ");
valorCompra = Convert.ToDecimal(Console.ReadLine());
Console.Write("Digite o valor pago: ");
valorPago = Convert.ToDecimal(Console.ReadLine());
valorTroco = valorPago - valorCompra;
Console.WriteLine("O valor do troco é: " + valorTroco.ToString("F2"));

