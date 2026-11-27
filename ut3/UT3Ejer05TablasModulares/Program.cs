Console.Write("¿Hasta qué tabla quieres ver?: ");
int limite = int.Parse(Console.ReadLine());

if (limite < 1)
{
    Console.WriteLine("Error: el número debe ser al menos 1.");
}
else
{
    for (int i = 1; i <= limite; i++)
    {
        MostrarTabla(i);
    }
}

static void MostrarTabla(int numero)
{
    Console.WriteLine("Tabla del " + numero);
    for (int i = 1; i <= 10; i++)
    {
        Console.WriteLine(numero + " x " + i + " = " + (numero * i));
    }
    Console.WriteLine();
}
