int[] fibonacci = new int[10];
fibonacci[0] = 0;
fibonacci[1] = 1;

for (int i = 2; i < fibonacci.Length; i++)
{
    fibonacci[i] = fibonacci[i - 1] + fibonacci[i - 2];
}

Console.Write("Fibonacci: ");
for (int i = 0; i < fibonacci.Length; i++)
{
    Console.Write(fibonacci[i] + " ");
}
