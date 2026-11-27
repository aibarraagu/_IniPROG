bool[] encendidos = { true, false, true, false, true };
int totalEncendidos = 0;

for (int i = 0; i < encendidos.Length; i++)
{
    if (encendidos[i])
    {
        Console.WriteLine("Ordenador " + (i + 1) + ": encendido");
        totalEncendidos++;
    }
    else
    {
        Console.WriteLine("Ordenador " + (i + 1) + ": apagado");
    }
}

Console.WriteLine("Total encendidos: " + totalEncendidos);
