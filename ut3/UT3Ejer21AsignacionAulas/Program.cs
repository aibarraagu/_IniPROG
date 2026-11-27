int[] aulas = new int[4];
int total = 0;

while (true)
{
    Console.Write("Inicial del apellido (0 o vacío para salir): ");
    string entrada = Console.ReadLine().ToUpper();

    if (entrada == "0" || entrada == "")
    {
        break;
    }

    if (entrada.Length != 1 || entrada[0] < 'A' || entrada[0] > 'Z')
    {
        Console.WriteLine("Entrada no válida.");
        continue;
    }

    char letra = entrada[0];
    if (letra <= 'F') aulas[0]++;
    else if (letra <= 'J') aulas[1]++;
    else if (letra <= 'N') aulas[2]++;
    else aulas[3]++;

    total++;
}

Console.WriteLine();
for (int i = 0; i < aulas.Length; i++)
{
    Console.WriteLine("Aula " + (i + 1) + ": " + aulas[i]);
}
Console.WriteLine("Total: " + total);

if (total == 0)
{
    Console.WriteLine("No se ha asignado alumnado.");
}
else
{
    int maximo = 0;
    for (int i = 0; i < aulas.Length; i++)
    {
        if (aulas[i] > maximo) maximo = aulas[i];
    }

    Console.Write("Aulas con más asignaciones: ");
    bool primero = true;
    for (int i = 0; i < aulas.Length; i++)
    {
        if (aulas[i] == maximo)
        {
            if (!primero) Console.Write(" y ");
            Console.Write(i + 1);
            primero = false;
        }
    }
    Console.WriteLine();
}
