int[] primeraRonda = { 12, 16, 10, 14, 11 };
int[] segundaRonda = { 15, 12, 10, 17, 13 };

int partidasMejoran = 0;
int mayorMejora = 0;
int partidaMayorMejora = 0;

for (int i = 0; i < primeraRonda.Length; i++)
{
    int diferencia = segundaRonda[i] - primeraRonda[i];

    if (diferencia > 0)
    {
        Console.WriteLine("Partida " + (i + 1) + ": sube " + diferencia + " puntos");
        partidasMejoran++;

        if (diferencia > mayorMejora)
        {
            mayorMejora = diferencia;
            partidaMayorMejora = i + 1;
        }
    }
    else if (diferencia < 0)
    {
        Console.WriteLine("Partida " + (i + 1) + ": baja " + (-diferencia) + " puntos");
    }
    else
    {
        Console.WriteLine("Partida " + (i + 1) + ": se mantiene");
    }
}

Console.WriteLine("Partidas que mejoran: " + partidasMejoran);

if (partidasMejoran > 0)
{
    Console.WriteLine("Mayor mejora: partida " + partidaMayorMejora + " (+" + mayorMejora + " puntos)");
}
else
{
    Console.WriteLine("Ninguna partida ha mejorado.");
}
