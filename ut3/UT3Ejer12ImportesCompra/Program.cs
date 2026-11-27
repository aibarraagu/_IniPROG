double[] importes = { 2.50, 4.75, 1.25, 3.00 };
double total = 0;

for (int i = 0; i < importes.Length; i++)
{
    Console.WriteLine($"Producto {i + 1}: {importes[i]:F2} €");
    total += importes[i];
}

Console.WriteLine($"Total: {total:F2} €");
