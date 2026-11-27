string[] solicitudes = { "HDMI", "USB", "HDMI", "RED", "USB", "VGA" };
string[] codigosUnicos = new string[solicitudes.Length];
int cantidadUnicos = 0;
int duplicados = 0;

for (int i = 0; i < solicitudes.Length; i++)
{
    bool encontrado = false;

    for (int j = 0; j < cantidadUnicos; j++)
    {
        if (codigosUnicos[j] == solicitudes[i])
        {
            encontrado = true;
            break;
        }
    }

    if (encontrado)
    {
        duplicados++;
    }
    else
    {
        codigosUnicos[cantidadUnicos] = solicitudes[i];
        cantidadUnicos++;
    }
}

Console.Write("Códigos únicos: ");
for (int i = 0; i < cantidadUnicos; i++)
{
    Console.Write(codigosUnicos[i] + " ");
}
Console.WriteLine();
Console.WriteLine("Solicitudes duplicadas: " + duplicados);
