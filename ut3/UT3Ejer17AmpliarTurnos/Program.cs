string[] turnos = { "Ane", "Iker", "Nora" };
Console.WriteLine("Turnos iniciales: " + turnos.Length);

Console.Write("¿Cuántas personas nuevas quieres añadir? ");
int nuevas = int.Parse(Console.ReadLine());

string[] turnosAmpliados = new string[turnos.Length + nuevas];

for (int i = 0; i < turnos.Length; i++)
{
    turnosAmpliados[i] = turnos[i];
}

for (int i = turnos.Length; i < turnosAmpliados.Length; i++)
{
    Console.Write("Nombre de la persona nueva " + (i - turnos.Length + 1) + ": ");
    turnosAmpliados[i] = Console.ReadLine();
}

Console.WriteLine();
Console.WriteLine("Longitud del array original: " + turnos.Length);
Console.WriteLine("Longitud del array ampliado: " + turnosAmpliados.Length);

Console.Write("Orden de atención: ");
for (int i = 0; i < turnosAmpliados.Length; i++)
{
    Console.Write(turnosAmpliados[i] + " ");
}
