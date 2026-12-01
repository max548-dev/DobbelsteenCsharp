while (true)
{
    GooiDobbelstenen();

    Console.WriteLine();
    Console.WriteLine("Enter = opnieuw gooien, andere toets = afsluiten");

    ConsoleKeyInfo toets = Console.ReadKey(true);

    if (toets.Key != ConsoleKey.Enter)
    {
        break;
    }

    Console.Clear();
}

void GooiDobbelstenen()
{
    int aantal;

    while (true)
    {
        Console.Write("Hoeveel dobbelstenen wil je gooien? ");

        if (int.TryParse(Console.ReadLine(), out aantal) && aantal > 0)
        {
            break;
        }

        Console.WriteLine("Dat is geen geldig getal, probeer opnieuw.");
    }

    int totaal = 0;

    for (int i = 1; i <= aantal; i++)
    {
        int worp = Random.Shared.Next(1, 7);
        Console.WriteLine($"Dobbelsteen {i}: {worp}");
        totaal += worp;
    }

    Console.WriteLine($"Totaal: {totaal}");
}