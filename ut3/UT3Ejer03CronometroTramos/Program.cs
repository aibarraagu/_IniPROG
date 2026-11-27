Console.Write("Minutos del primer tramo: ");
int min1 = int.Parse(Console.ReadLine()!);
Console.Write("Segundos del primer tramo: ");
int seg1 = int.Parse(Console.ReadLine()!);

Console.Write("Minutos del segundo tramo: ");
int min2 = int.Parse(Console.ReadLine()!);
Console.Write("Segundos del segundo tramo: ");
int seg2 = int.Parse(Console.ReadLine()!);

int totalTramo1 = ConvertirASegundos(min1, seg1);
int totalTramo2 = ConvertirASegundos(min2, seg2);
int totalRuta = totalTramo1 + totalTramo2;

Console.WriteLine();
Console.WriteLine("Primer tramo: " + totalTramo1 + " segundos");
Console.WriteLine("Segundo tramo: " + totalTramo2 + " segundos");
Console.WriteLine("Duración total: " + totalRuta + " segundos");

static int ConvertirASegundos(int minutos, int segundos)
{
    return (minutos * 60) + segundos;
}
