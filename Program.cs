// See https://aka.ms/new-console-template for more information
Random random = new Random();
int secretNumber = random.Next(1, 101);
int guess = 0;
int attempts = 0;

Console.WriteLine("Gissa ett tal mellan 1 och 100");

while (guess != secretNumber)
{
    Console.Write("Din gissning: ");
    string input = Console.ReadLine();
    if (int.TryParse(input, out guess))
    {
        attempts++;
        if (guess < secretNumber)
        {
            Console.WriteLine("För lågt, försök igen");
        }
        else if (guess > secretNumber)
        {
            Console.WriteLine("För högt, försök igen");
        }
        else
        {
            Console.WriteLine($"Rätt! Du gissade rätt tal på {attempts} försök.");
        }
    }
    else
    {
        Console.WriteLine("Skriv in ett giltigt heltal");
    }
}