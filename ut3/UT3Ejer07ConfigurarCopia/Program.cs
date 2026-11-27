int hora = LeerEnteroEnRango("Hora de inicio (0-23): ", 0, 23);
int minuto = LeerEnteroEnRango("Minuto de inicio (0-59): ", 0, 59);
int dias = LeerEnteroEnRango("Días de conservación (1-30): ", 1, 30);

Console.WriteLine();
Console.WriteLine("Hora de inicio: " + hora + " h y " + minuto + " min");
Console.WriteLine("Conservación: " + dias + " días");

static int LeerEnteroEnRango(string mensaje, int minimo, int maximo)
{
    int valor;
    while (true)
    {
        Console.Write(mensaje);
        valor = int.Parse(Console.ReadLine());
        if (valor >= minimo && valor <= maximo)
        {
            return valor;
        }
        Console.WriteLine("Valor fuera de rango.");
    }
}
