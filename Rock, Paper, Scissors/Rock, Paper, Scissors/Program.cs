/*  Author: Alex
    Project: Rock, Paper, Scissors
    Filename: Program.cs
    Purpose: 
    Psuedocode:
*/

namespace RockPaperScissors;

class Program
{
    static void Main(string[] args)
    {
        // Declaring Variables
        int wins = 0;
        int losses = 0;
        Random rnd = new Random();
        string computerChoice = rnd.Next("rock", "paper", "scissors");
        Console.WriteLine("Welcome to Rock, Paper, Scissors! \nWhat is your choice? (R)ock, (P)aper, or (S)cissors?");
        string userChoice = Console.ReadLine().ToUpper();
        if (userChoice == "R" || userChoice == "P" || userChoice == "S")
        {
        
        }
        else
        {
            Console.WriteLine("Invalid choice. Please try again.");
        }
    }

}