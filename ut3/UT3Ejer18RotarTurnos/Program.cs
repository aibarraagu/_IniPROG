string[] turnos = { "Ane", "Iker", "Nora", "Oier" };

Console.Write("Rotaciones: ");
int rotaciones = int.Parse(Console.ReadLine());

for (int i = 0; i < rotaciones; i++)
{
    RotarUnaPosicion(turnos);
}

Console.Write("Orden final: ");
for (int i = 0; i < turnos.Length; i++)
{
    Console.Write(turnos[i] + " ");
}

static void RotarUnaPosicion(string[] turnos)
{
    string primero = turnos[0];
    for (int i = 0; i < turnos.Length - 1; i++)
    {
        turnos[i] = turnos[i + 1];
    }
    turnos[turnos.Length - 1] = primero;
}
