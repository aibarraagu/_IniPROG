Console.Write("Límite: ");
int limite = int.Parse(Console.ReadLine());

if (limite < 1 || limite > 100)
{
    Console.WriteLine("Error: el límite debe estar entre 1 y 100.");
}
else
{
    int primosEncontrados = 0;
    for (int i = 1; i <= limite; i++)
    {
        if (EsPrimo(i))
        {
            Console.WriteLine(i);
            primosEncontrados++;
        }
    }
    Console.WriteLine("Primos encontrados: " + primosEncontrados);
}

static int ContarDivisores(int numero)
{
    int divisores = 0;
    for (int i = 1; i <= numero; i++)
    {
        if (numero % i == 0)
        {
            divisores++;
        }
    }
    return divisores;
}

static bool EsPrimo(int numero)
{
    return ContarDivisores(numero) == 2;
}
