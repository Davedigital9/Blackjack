using System;

Console.WriteLine("Welcome to BlackJack");
Console.WriteLine("\nThe rules are simple. Press 'h' to take another card selected at random (1-11).");
Console.WriteLine("Or press 's' to stop. If your total exceeds 21, you lose.");
Console.WriteLine("\nPress Enter to continue...");
Console.ReadLine();

Random rnd = new Random();
int total = 0;
bool playing = true;

while (playing)
{
    int card = rnd.Next(1, 12); // Card value between 1 and 11
    Console.WriteLine($"\nYou drew a card: {card}");
    total += card;
    Console.WriteLine($"Your total is: {total}");

    if (total > 21)
    {
        Console.WriteLine("You lose! Your total exceeded 21.");
        break;
    }

    Console.WriteLine("Do you want to hit (h) or stand (s)?");
    string decision = Console.ReadLine()?.Trim().ToLower();

    if (decision == "s")
    {
        Console.WriteLine($"You stopped with a total of {total}.");
        playing = false;
    }
    else if (decision != "h")
    {
        Console.WriteLine("Invalid input. Please enter 'h' to hit or 's' to stand.");
    }
}
Console.WriteLine("\nPress Enter to exit...");
Console.ReadLine();