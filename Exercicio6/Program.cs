Console.Write("Digite o primeiro valor: ");
int v5 = int.Parse(Console.ReadLine());
Console.Write("Digite o segundo valor: ");
int v6 = int.Parse(Console.ReadLine());
double mediaGeo = Math.Sqrt(v5 * v6);
Console.WriteLine("A média geométrica dos dois valores é: {0}", mediaGeo);