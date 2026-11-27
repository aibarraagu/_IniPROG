int[] tiempos = new int[5];
int suma = 0;

for (int i = 0; i < tiempos.Length; i++)
{
    int tiempo;
    do
    {
        Console.Write("Tiempo del equipo " + (i + 1) + " (s): ");
        tiempo = int.Parse(Console.ReadLine());
    } while (tiempo <= 0);

    tiempos[i] = tiempo;
    suma += tiempo;
}

double media = (double)suma / tiempos.Length;
Console.WriteLine("Tiempo medio: " + media + " s");

bool haySuperiores = false;
for (int i = 0; i < tiempos.Length; i++)
{
    if (tiempos[i] > media)
    {
        Console.WriteLine("Equipo " + (i + 1) + ": " + tiempos[i] + " s");
        haySuperiores = true;
    }
}

if (!haySuperiores)
{
    Console.WriteLine("Ningún equipo supera la media.");
}
