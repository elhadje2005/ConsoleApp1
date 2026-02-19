// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
static void nombrePremier(int n)
{
    for (var i = 1; i < n; i++)
    {
        var pass = false;
        for (var j = 2; j < i/2; j++) {
            if (i % j == 0 & i != j)
            {
                pass = true;
                break;
            }
        }
        if (!pass)
        {
            Console.WriteLine($"Prime number is: " + i);
        }
    }
    Console.ReadLine();
}

nombrePremier(10);

static int[] renduMonnaie(int n)
{
    var rendu = new int[3];
    var pieces = new int[] { 2, 5, 10 };

    return rendu;
}