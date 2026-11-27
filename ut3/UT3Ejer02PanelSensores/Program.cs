MostrarLectura("Aula 1",22,45);
MostrarLectura("Taller",19,55);
MostrarLectura("Patio",12,70);
static void MostrarLectura(string lugar, int temperatura, int humedad)
{
    Console.WriteLine(lugar + " | Temperatura: " + temperatura + " | Humedad: " + humedad + " %");
}

