Console.Write("Digite o valor em graus Celsius: ");
double celsius = double.Parse(Console.ReadLine());
double fahrenheit = ((celsius * 9) / 5) + 32;
Console.WriteLine("O valor em graus Fahrenheit é: {0}", fahrenheit);