/*  Author: Alex
    Projectname: Science Quiz using if
    Filename: Program.cs
    Purpose: To quiz the user on science questions then to give them a score.
    Psuedocode: Using if statements, I keep track if the user answered correctly, if so there score increases, if not the score decreases, and if its a invalid input they don't get a score for that question.
*/
namespace GS03_02;

class Program
{
    static void Main(string[] args)
    {
        int score = 0;
        Console.WriteLine("Hello! What is your name?");
        string studentName = Console.ReadLine();
        Console.WriteLine("Welcome " + studentName + ", to my science quiz! Everything will be multiple choice.");
        
        //Question 1
        Console.WriteLine("First question " + studentName + ", what is the periodic symbol for water?");
        Console.WriteLine("A. H2O | B. O2 | C. H2 | D. WA");
        string userAnswer = Console.ReadLine().ToUpper();
        if (userAnswer == "A")
        {
            Console.WriteLine("Correct!");
            score += 4;
        }
        else if (userAnswer == "B" || userAnswer == "C" || userAnswer == "D")
        {
            Console.WriteLine("Incorrect! The correct answer is A.");
            score -= 1;
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
        }

        //Question 2
        Console.WriteLine("Second question " + studentName + ", which of these listed here is not a planet?");
        Console.WriteLine("A. Mars | B. Venus | C. Pluto | D. Jupiter");
        userAnswer = Console.ReadLine().ToUpper(); 
        if (userAnswer == "C")
        {
            Console.WriteLine("Correct!");
            score += 4;
        }
        else if (userAnswer == "A" || userAnswer == "B" || userAnswer == "D")
        {
            Console.WriteLine("Incorrect! The correct answer is C.");
            score -= 1;
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
        }

        //Question 3
        Console.WriteLine("Third and last question " + studentName + ", how do all the clocks know what time it is?");
        Console.WriteLine("A. Built in clock | B. Synchronized with a central time source | C. Set by the user | D. Based off the sun");
        userAnswer = Console.ReadLine().ToUpper();
        if (userAnswer == "B")
        {
            Console.WriteLine("Correct!");
            score += 4;
        }
        else if (userAnswer == "A" || userAnswer == "C" || userAnswer == "D")
        {
            Console.WriteLine("Incorrect! The correct answer is B.");
            score -= 1;
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
        }

        Console.WriteLine(studentName + ", your final score is: " + score);
    }
}
