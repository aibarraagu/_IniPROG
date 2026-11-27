int mediciones = 0;
int sumaTiempos = 0;
int maximaLatencia = 0;
int latenciasAltas = 0;
int opcion;

do
{
    MostrarMenu();
    opcion = int.Parse(Console.ReadLine());

    if (opcion == 1)
    {
        int ms = LeerMedicion();
        string estado = ClasificarLatencia(ms);
        Console.WriteLine("Estado: " + estado);

        mediciones++;
        sumaTiempos += ms;
        if (ms > maximaLatencia) maximaLatencia = ms;
        if (ms > 120) latenciasAltas++;
    }
    else if (opcion == 2)
    {
        MostrarInforme(mediciones, sumaTiempos, maximaLatencia, latenciasAltas);
    }
    else if (opcion != 0)
    {
        Console.WriteLine("Opción no válida.");
    }
} while (opcion != 0);

static void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("--- MONITOR DE LATENCIA ---");
    Console.WriteLine("1. Registrar medición");
    Console.WriteLine("2. Consultar informe");
    Console.WriteLine("0. Salir");
    Console.Write("Elige una opción: ");
}

static int LeerMedicion()
{
    while (true)
    {
        Console.Write("Introduce latencia en ms (1-2000): ");
        int valor = int.Parse(Console.ReadLine());
        if (valor >= 1 && valor <= 2000)
        {
            return valor;
        }
        Console.WriteLine("Valor fuera de rango.");
    }
}

static string ClasificarLatencia(int ms)
{
    if (ms <= 50) return "Buena";
    if (ms <= 120) return "Moderada";
    return "Alta";
}

static void MostrarInforme(int total, int suma, int maxima, int altas)
{
    Console.WriteLine();
    if (total == 0)
    {
        Console.WriteLine("Todavía no hay mediciones.");
    }
    else
    {
        int media = suma / total;
        Console.WriteLine("--- INFORME DE LATENCIA ---");
        Console.WriteLine("Mediciones registradas: " + total);
        Console.WriteLine("Latencia media: " + media + " ms");
        Console.WriteLine("Latencia máxima: " + maxima + " ms");
        Console.WriteLine("Mediciones con latencia alta: " + altas);
    }
}
