Console.Write("Número de alumnos: ");
int totalAlumnos = int.Parse(Console.ReadLine());

if (totalAlumnos < 1)
{
    Console.WriteLine("Error: debe haber al menos un alumno.");
}
else
{
    double sumaNotas = 0;
    int aprobados = 0;
    int suspensos = 0;
    double notaMaxima = -1;
    double notaMinima = 11;

    for (int i = 1; i <= totalAlumnos; i++)
    {
        double nota = LeerNota(i);
        string calificacion = ObtenerCalificacion(nota);
        Console.WriteLine("Calificación: " + calificacion);

        sumaNotas += nota;
        if (nota >= 5) aprobados++;
        else suspensos++;

        if (nota > notaMaxima) notaMaxima = nota;
        if (nota < notaMinima) notaMinima = nota;
    }

    double media = Math.Round(sumaNotas / totalAlumnos, 2);
    MostrarResumen(media, aprobados, suspensos, notaMaxima, notaMinima);
}

static double LeerNota(int alumno)
{
    while (true)
    {
        Console.Write("Nota del alumno " + alumno + " (0-10): ");
        double nota = double.Parse(Console.ReadLine());
        if (nota >= 0 && nota <= 10)
        {
            return nota;
        }
        Console.WriteLine("Nota incorrecta.");
    }
}

static string ObtenerCalificacion(double nota)
{
    if (nota < 5) return "Suspenso";
    if (nota < 7) return "Aprobado";
    if (nota < 9) return "Notable";
    return "Sobresaliente";
}

static void MostrarResumen(double media, int aprobados, int suspensos, double maxima, double minima)
{
    Console.WriteLine();
    Console.WriteLine("--- RESULTADOS ---");
    Console.WriteLine("Nota media: " + media);
    Console.WriteLine("Aprobados: " + aprobados);
    Console.WriteLine("Suspensos: " + suspensos);
    Console.WriteLine("Nota más alta: " + maxima);
    Console.WriteLine("Nota más baja: " + minima);
}
