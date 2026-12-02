/*  Author: Alex
    Project Name: Computer Programming Quiz using switch
    Filename: Program.cs
    Purpose: Computer programming quiz that uses switch to determine if the user is correct or incorrect.
    Pseudocode: Uses switch statements to determine if the user is correct or incorrect. If the user is correct, they will receive a point. If they are incorrect, they will lose 0.25 points. 
*/
namespace GS03_03;

class Program
{
    static void Main(string[] args)
    {
        double score = 0;
        Console.WriteLine("What is your name?");
        string studentName = Console.ReadLine();
        Console.WriteLine("Hello " + studentName + ", welcome to my Computer Programming Quiz! Everything will be multiple choice.");

        //Question 1
        Console.WriteLine("First question " + studentName + ", how do you display a output in C#?");
        Console.WriteLine("A. Console.WriteLine() | B. Console.Write() | C. print() | D. Output()");
        string userAnswer = Console.ReadLine().ToUpper();
        switch (userAnswer)
        {
            case "A":
                Console.WriteLine("Correct!");
                score++;
                break;
            case "B":
            case "C":
            case "D":
                Console.WriteLine("Incorrect!");
                score -= 0.25;
                break;
        }

        //Question 2
        Console.WriteLine("Second question " + studentName + ", what is the correct way to declare a  whole number variable in C#?");
        Console.WriteLine("A. float num; | B. int num; | C. string num; | D. double num;");
        userAnswer = Console.ReadLine().ToUpper();
        switch (userAnswer)
        {

            case "B":
                Console.WriteLine("Correct!");
                score++;
                break;
            case "A":
            case "C":
            case "D":
                Console.WriteLine("Incorrect!");
                score -= 0.25;
                break;
        }

        //Question 3
        Console.WriteLine("Third question " + studentName + ", what is the correct way to declare a decimal variable in C#?");
        Console.WriteLine("A. float num; | B. int num; | C. string num; | D. double num;");
        userAnswer = Console.ReadLine().ToUpper();
        switch (userAnswer)
        {
            case "D":
                Console.WriteLine("Correct!");
                score++;
                break;
            case "A":
            case "B":
            case "C":
                Console.WriteLine("Incorrect!");
                score -= 0.25;
                break;
        }
        Console.WriteLine(studentName + ", your final score is: " + score);
    }
}

