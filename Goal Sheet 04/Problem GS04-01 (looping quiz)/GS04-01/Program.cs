/*  Author: Alex
    Project: GS04-01
    Filename: Program.cs
    Purpose: Science quiz that uses while loops to repeat questions until the user gets it right.
    Psuedocode: While loop that repeats the questions until they get it right, and a while loop that repeats the quiz until they say no.
*/

namespace GS04_01;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("What is your name:");
        string studentName = Console.ReadLine();
        Console.WriteLine($"Hello {studentName}, welcome to my science quiz! Everything will be multiple choice.");
        bool playAgain = true;
        while (playAgain)
        {
            bool isCorrect = false;
            while (isCorrect == false)
            {
                Console.WriteLine($"First Question {studentName}, what is the periodic symbol for water?");
                Console.WriteLine("A. H2O | B. O2 | C. H2 | D. WA");
                string userAnswer = Console.ReadLine().ToUpper();
                if (userAnswer == "A")
                {
                    Console.WriteLine("Correct!");
                    isCorrect = true;
                }
                else if (userAnswer == "B" || userAnswer == "C" || userAnswer == "D")
                {
                    Console.WriteLine("Incorrect, please try again.");
                }
                else
                {
                    Console.WriteLine("Please enter A, B, C, or D.");
                }
            }
            isCorrect = false;
            while (isCorrect == false)
            {
                Console.WriteLine($"Second question {studentName}, which of these listed here is not a planet?");
                Console.WriteLine("A. Mars | B. Venus | C. Pluto | D. Jupiter");
                string userAnswer = Console.ReadLine().ToUpper();
                if (userAnswer == "C")
                {
                    Console.WriteLine("Correct!");
                    isCorrect = true;
                }
                else if (userAnswer == "A" || userAnswer == "B" || userAnswer == "D")
                {
                    Console.WriteLine("Incorrect, please try again.");
                }
                else
                {
                    Console.WriteLine("Please enter A, B, C, or D.");
                }
            }
            isCorrect = false;
            while (isCorrect == false)
            {
                Console.WriteLine($"Third and last question {studentName}, how do all the clocks know what time it is?");
                Console.WriteLine("A. Built in clock | B. Synchronized with a central time source | C. Set by the user | D. Based off the sun");
                string userAnswer = Console.ReadLine().ToUpper();
                if (userAnswer == "B")
                {
                    Console.WriteLine("Correct!");
                    isCorrect = true;
                }
                else if (userAnswer == "A" || userAnswer == "C" || userAnswer == "D")
                {
                    Console.WriteLine("Incorrect, please try again.");
                }
                else
                {
                    Console.WriteLine("Please enter A, B, C, or D.");
                }

            }
            Console.WriteLine("Take the quiz again? (Y/N)");
            string playAgainAnswer = Console.ReadLine().ToUpper();
            if (playAgainAnswer != "Y")
            {
                playAgain = false;
            }
        }
    }
}
