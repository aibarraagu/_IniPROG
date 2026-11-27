string[] plazas = { "", "", "", "", "" };
int opcion;

do
{
    Console.WriteLine();
    Console.WriteLine("1. Aparcar vehículo");
    Console.WriteLine("2. Retirar vehículo");
    Console.WriteLine("3. Consultar plazas");
    Console.WriteLine("4. Salir");
    Console.Write("Opción: ");
    opcion = int.Parse(Console.ReadLine());

    if (opcion == 1)
    {
        Console.Write("Matrícula: ");
        string matricula = Console.ReadLine();

        if (BuscarPlaza(plazas, matricula) != -1)
        {
            Console.WriteLine("El vehículo ya está dentro.");
        }
        else
        {
            int libre = BuscarPlaza(plazas, "");
            if (libre == -1)
            {
                Console.WriteLine("Aparcamiento lleno.");
            }
            else
            {
                plazas[libre] = matricula;
                Console.WriteLine("Plaza asignada: " + (libre + 1));
            }
        }
    }
    else if (opcion == 2)
    {
        Console.Write("Matrícula a retirar: ");
        string matricula = Console.ReadLine();
        int indice = BuscarPlaza(plazas, matricula);

        if (indice == -1)
        {
            Console.WriteLine("Vehículo no encontrado.");
        }
        else
        {
            plazas[indice] = "";
            Console.WriteLine("Vehículo retirado.");
        }
    }
    else if (opcion == 3)
    {
        int libres = 0;
        for (int i = 0; i < plazas.Length; i++)
        {
            if (plazas[i] == "")
            {
                Console.WriteLine("Plaza " + (i + 1) + ": Libre");
                libres++;
            }
            else
            {
                Console.WriteLine("Plaza " + (i + 1) + ": " + plazas[i]);
            }
        }
        Console.WriteLine("Plazas libres: " + libres);
    }
    else if (opcion != 4)
    {
        Console.WriteLine("Opción no válida.");
    }
} while (opcion != 4);

static int BuscarPlaza(string[] plazas, string matricula)
{
    for (int i = 0; i < plazas.Length; i++)
    {
        if (plazas[i] == matricula)
        {
            return i;
        }
    }
    return -1;
}
