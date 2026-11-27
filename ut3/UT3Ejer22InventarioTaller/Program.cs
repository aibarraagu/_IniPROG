string[] materiales = { "Ratón", "Teclado", "Cable HDMI", "Adaptador" };
int[] unidades = { 8, 3, 0, 5 };
int minimo = 5;

Console.Write("Material recibido: ");
string nombre = Console.ReadLine();

int indice = BuscarMaterial(materiales, nombre);

if (indice != -1)
{
    Console.Write("Unidades recibidas: ");
    int recibidas = int.Parse(Console.ReadLine());
    unidades[indice] += recibidas;
}
else
{
    Console.WriteLine("Material no encontrado");
}

Console.WriteLine();
Console.WriteLine("--- MATERIALES QUE HAY QUE REPONER ---");
bool hayQueReponer = false;

for (int i = 0; i < materiales.Length; i++)
{
    if (unidades[i] < minimo)
    {
        Console.WriteLine(materiales[i] + ": quedan " + unidades[i] + " unidades");
        hayQueReponer = true;
    }
}

if (!hayQueReponer)
{
    Console.WriteLine("No hace falta reponer material.");
}

static int BuscarMaterial(string[] materiales, string nombre)
{
    for (int i = 0; i < materiales.Length; i++)
    {
        if (materiales[i] == nombre)
        {
            return i;
        }
    }
    return -1;
}
