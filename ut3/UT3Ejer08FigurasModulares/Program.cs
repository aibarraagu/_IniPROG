Console.Write("Altura (1-10): ");
int altura = int.Parse(Console.ReadLine());
Console.Write("Símbolo: ");
char simbolo = char.Parse(Console.ReadLine());

Console.WriteLine("1. Triángulo creciente");
Console.WriteLine("2. Triángulo decreciente");
Console.WriteLine("3. Cuadrado");
Console.Write("Opción: ");
int opcion = int.Parse(Console.ReadLine());

switch (opcion)
{
    case 1:
        DibujarTrianguloCreciente(altura, simbolo);
        break;
    case 2:
        DibujarTrianguloDecreciente(altura, simbolo);
        break;
    case 3:
        DibujarCuadrado(altura, simbolo);
        break;
    default:
        Console.WriteLine("Opción no válida.");
        break;
}

static void DibujarFila(int cantidad, char simbolo)
{
    for (int i = 0; i < cantidad; i++)
    {
        Console.Write(simbolo);
    }
    Console.WriteLine();
}

static void DibujarTrianguloCreciente(int altura, char simbolo)
{
    for (int i = 1; i <= altura; i++)
    {
        DibujarFila(i, simbolo);
    }
}

static void DibujarTrianguloDecreciente(int altura, char simbolo)
{
    for (int i = altura; i >= 1; i--)
    {
        DibujarFila(i, simbolo);
    }
}

static void DibujarCuadrado(int altura, char simbolo)
{
    for (int i = 1; i <= altura; i++)
    {
        DibujarFila(altura, simbolo);
    }
}
