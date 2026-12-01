/*  Author: Alexander Grynov
    Projectname: Looping Maze
    Filename: Program.cs
    Purpose: Maze game that uses loops and switches.
    Psuedocode: Uses switches in a while loop to go through rooms using the users input.
*/
namespace GS04_05;

class Program
{
    static void Main(string[] args)
    {
        int room = 1;
        Console.WriteLine("Welcome to my maze, you can move through the maze by inputting (U, D, L, R)");
        string input;
        while (room != 9)
        {
            switch (room)
            {
                case 1:
                    Console.WriteLine("You are in the starting room, you can go (R)ight or (D)own");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "D") { room = 4; }
                    else if (input.ToUpper() == "R") { room = 2; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 2:
                    Console.WriteLine("You can go (L)eft or (D)own or (R)ight");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "L") { room = 1; }
                    else if (input.ToUpper() == "D") { room = 5; }
                    else if (input.ToUpper() == "R") { room = 3; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 3:
                    Console.WriteLine("You can go (L)eft");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "L") { room = 2; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 4:
                    Console.WriteLine("You can go (U)p or R(ight) or (D)own");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "U") { room = 1; }
                    else if (input.ToUpper() == "R") { room = 5; }
                    else if (input.ToUpper() == "D") { room = 7; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 5:
                    Console.WriteLine("You can go (U)p or (R)ight or (L)eft");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "U") { room = 2; }
                    else if (input.ToUpper() == "R") { room = 6; }
                    else if (input.ToUpper() == "L") { room = 4; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 6:
                    Console.WriteLine("You can go (L)eft");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "L") { room = 5; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 7:
                    Console.WriteLine("You can go (U)p or (R)ight");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "U") { room = 4; }
                    else if (input.ToUpper() == "R") { room = 8; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 8:
                    Console.WriteLine("You can go (L)eft or (R)ight");
                    input = Console.ReadLine();
                    if (input.ToUpper() == "L") { room = 7; }
                    else if (input.ToUpper() == "R") { room = 9; }
                    else { Console.WriteLine("Invalid input, please try again."); }
                    break;
                case 9:    
                    break;   
            }
        }
        Console.WriteLine("You have reached the end of the maze, congratulations!");
    }
}
