Console.Write("Digite a cotação do dólar: ");
double cotacao = double.Parse(Console.ReadLine());
Console.Write("Digite a quantia em dólares: ");
double quantia = double.Parse(Console.ReadLine());
double valorReais = cotacao * quantia;
Console.WriteLine("O valor proporcional em reais é: {0}", valorReais);