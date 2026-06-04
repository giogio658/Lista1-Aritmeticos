Console.Write("Digite o valor em milhas marítimas: ");
double milhas = double.Parse(Console.ReadLine());
double quilometros = milhas * 1.852;
Console.WriteLine("O valor em quilômetros é: {0}", quilometros);