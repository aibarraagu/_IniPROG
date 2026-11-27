string[] incidencias = { "RED", "AUDIO", "RED", "PANTALLA", "USB" };

Console.Write("Código: ");
string codigo = Console.ReadLine();

int primera = -1;
int ultima = -1;
int total = 0;

for (int i = 0; i < incidencias.Length; i++)
{
    if (incidencias[i] == codigo)
    {
        if (primera == -1)
        {
            primera = i + 1;
        }
        ultima = i + 1;
        total++;
    }
}

if (total == 0)
{
    Console.WriteLine("El código no aparece en el historial.");
}
else
{
    Console.WriteLine("Primera incidencia: " + primera);
    Console.WriteLine("Última incidencia: " + ultima);
    Console.WriteLine("Total de coincidencias: " + total);
}

Console.WriteLine();
Console.Write("Historial con el for hacia atrás: ");
for (int i = incidencias.Length - 1; i >= 0; i--)
{
    Console.Write(incidencias[i] + " ");
}
Console.WriteLine();
Console.WriteLine("Código en el índice 0: " + incidencias[0]);

Array.Reverse(incidencias);

Console.WriteLine();
Console.Write("Historial con Array.Reverse y el for hacia delante: ");
for (int i = 0; i < incidencias.Length; i++)
{
    Console.Write(incidencias[i] + " ");
}
Console.WriteLine();
Console.WriteLine("Código en el índice 0: " + incidencias[0]);
