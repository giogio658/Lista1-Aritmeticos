Console.Write("Digite o primeiro valor: ");
double n1 = double.Parse(Console.ReadLine());
Console.Write("Digite o segundo valor: ");
double n2 = double.Parse(Console.ReadLine());
double resultado = Math.Pow(n1, n2);
Console.WriteLine("O valor de {0} elevado a {1} é: {2}", n1, n2, resultado);