int[] resultados = { 0, 1, 1, 0, 1, 1, 1 };

int rachaActual = 0;
int inicioActual = 0;
int mejorRacha = 0;
int mejorInicio = 0;

for (int i = 0; i < resultados.Length; i++)
{
    if (resultados[i] == 1)
    {
        if (rachaActual == 0)
        {
            inicioActual = i + 1;
        }
        rachaActual++;

        if (rachaActual > mejorRacha)
        {
            mejorRacha = rachaActual;
            mejorInicio = inicioActual;
        }
    }
    else
    {
        rachaActual = 0;
    }
}

if (mejorRacha == 0)
{
    Console.WriteLine("No ha habido ninguna racha.");
}
else
{
    Console.WriteLine("Racha más larga: " + mejorRacha + " pruebas");
    Console.WriteLine("Empieza en la prueba: " + mejorInicio);
}
