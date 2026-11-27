int[] numeros = { 7, 2, 9, 2, -1 };

Console.Write("Antes:   ");
for (int i = 0; i < numeros.Length; i++)
{
    Console.Write(numeros[i] + " ");
}
Console.WriteLine();

for (int i = 0; i < numeros.Length - 1; i++)
{
    int indiceMenor = i;

    for (int j = i + 1; j < numeros.Length; j++)
    {
        if (numeros[j] < numeros[indiceMenor])
        {
            indiceMenor = j;
        }
    }

    int aux = numeros[i];
    numeros[i] = numeros[indiceMenor];
    numeros[indiceMenor] = aux;
}

Console.Write("Después: ");
for (int i = 0; i < numeros.Length; i++)
{
    Console.Write(numeros[i] + " ");
}
