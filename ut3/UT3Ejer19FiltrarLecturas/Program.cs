int[] lecturas = { 15, -1, 0, -1, 21, 15 };

int validas = 0;
for (int i = 0; i < lecturas.Length; i++)
{
    if (lecturas[i] != -1)
    {
        validas++;
    }
}

int[] lecturasValidas = new int[validas];
int indiceNuevo = 0;

for (int i = 0; i < lecturas.Length; i++)
{
    if (lecturas[i] != -1)
    {
        lecturasValidas[indiceNuevo] = lecturas[i];
        indiceNuevo++;
    }
}

Console.WriteLine("Lecturas descartadas: " + (lecturas.Length - validas));

if (lecturasValidas.Length == 0)
{
    Console.WriteLine("No hay lecturas válidas");
}
else
{
    Console.Write("Lecturas válidas en orden de llegada: ");
    for (int i = 0; i < lecturasValidas.Length; i++)
    {
        Console.Write(lecturasValidas[i] + " ");
    }
    Console.WriteLine();
    Console.WriteLine("Tamaño del array de lecturas válidas: " + lecturasValidas.Length);

    Array.Sort(lecturasValidas);

    Console.Write("Lecturas válidas de menor a mayor: ");
    for (int i = 0; i < lecturasValidas.Length; i++)
    {
        Console.Write(lecturasValidas[i] + " ");
    }
    Console.WriteLine();

    Array.Reverse(lecturasValidas);

    Console.Write("Lecturas válidas de mayor a menor: ");
    for (int i = 0; i < lecturasValidas.Length; i++)
    {
        Console.Write(lecturasValidas[i] + " ");
    }
}
