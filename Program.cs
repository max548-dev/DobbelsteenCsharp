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
   int zijden = VraagDobbelsteen();
   int aantal = VraagAantal();

   int totaal = 0;

   for (int i = 1; i <= aantal; i++);
    {
        int worp = Random.Shared.Next(1, zijden + 1);
        Console.WriteLine($"d{zijden} #{i}: {worp}");
        totaal += worp;
    }

    Console.WriteLine($"Totaal: {totaal}");
}