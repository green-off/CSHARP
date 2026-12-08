
/*  Author: Alex
    Project: Rock, Paper, Scissors
    Filename: Program.cs
    Purpose: Play Rock, Paper, Scissors against the computer.
    Pseudocode: Variable for wins, losses, and ties. Random choice generator for computer. While loop to play game until user quits. Get user input and compare to computer choice. Display score and ask if user wants to play again.
*/

namespace RockPaperScissors;

class Program
{
    static void Main(string[] args)
    {
        // Declaring Variables and Random Choice Generator
        int wins = 0;
        int losses = 0;
        int ties = 0;
        Random rnd = new Random();
        string[] choices = { "Rock", "Paper", "Scissors" };
        bool playAgain = true;

        Console.WriteLine("Welcome to Rock, Paper, Scissors!");

        while (playAgain)
        {
            // Getting User Choice
            Console.WriteLine("\nWhat is your choice? (R)ock, (P)aper, or (S)cissors?");
            string userChoice = Console.ReadLine().ToUpper();

            // Generating Computer Choice
            string computerChoice = choices[rnd.Next(choices.Length)];

            // Game Logic
            if (userChoice == "R" || userChoice == "P" || userChoice == "S")
            {
                Console.WriteLine($"I choose {computerChoice}!");

                if ((userChoice == "R" && computerChoice == "Scissors") ||
                    (userChoice == "P" && computerChoice == "Rock") ||
                    (userChoice == "S" && computerChoice == "Paper"))
                {
                    Console.WriteLine("You win!");
                    wins++;
                }
                else if ((userChoice == "R" && computerChoice == "Paper") ||
                         (userChoice == "P" && computerChoice == "Scissors") ||
                         (userChoice == "S" && computerChoice == "Rock"))
                {
                    Console.WriteLine("You lose!");
                    losses++;
                }
                else
                {
                    Console.WriteLine("It's a tie!");
                    ties++;
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
                continue;
            }

            // Displaying Score
            Console.WriteLine($"Wins: {wins} | Losses: {losses} | Ties: {ties}");

            // Asking to Play Again
            Console.WriteLine("Would you like to play again? (Y/N)");
            string answer = Console.ReadLine().ToUpper();

            if (answer != "Y")
            {
                playAgain = false;
            }
        }

        Console.WriteLine("Thanks for playing!");
    }
}