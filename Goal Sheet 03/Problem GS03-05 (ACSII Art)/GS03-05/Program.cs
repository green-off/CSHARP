/*  Author: Alex
    Projectname: ACSII Art
    Filename: Program.cs
    Purpose: Output ASCII art based on user input
    Psuedocode: Using switch, output art based on userinput. I found out if you use @ before strings you can use multiple lines.
*/
namespace GS03_05;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Which ASCII art would you like to see?");
        Console.WriteLine("1. Puffer Fish");
        Console.WriteLine("2. Sea Horse");
        Console.WriteLine("3. Guitar");
        Console.Write("Enter your choice: ");
        string choice;
        choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                Console.WriteLine(@"                          .
                          A       ;
                |   ,--,-/ \---,-/|  ,
               _|\,'. /|      /|   `/|-.
           \`.'    /|      ,            `;.
          ,'\   A     A         A   A _ /| `.
        ,/  _              A       _  / _   /|  ;)
       /\  / \   ,  ,           A  /    /     `/|  
      /_| | _ \         ,     ,             ,/  \
     // | |/ `.\  ,-      ,       ,   ,/ ,/      \/
     / @| |@  / /'   \  \      ,              >  /|    ,--.
    |\_/   \_/ /      |  |           ,  ,/        \  ./' __:..
    |  __ __  |       |  | .--.  ,         >  >   |-'   /     `
  ,/| /  '  \ |       |  |     \      ,           |    /
 /  |<--.__,->|       |  | .    `.        >  >    /   (
/_,' \\  ^  /  \     /  /   `.    >--            /^\   |
      \\___/    \   /  /      \__'     \   \   \/   \  |
       `.   |/          ,  ,                  /`\    \  )
         \  '  |/    ,       V    \          /        `-\
          `|/  '  V      V           \    \.'            \_
           '`-.       V       V        \./'\
               `|/-.      \ /   \ /,---`\
                /   `._____V_____V'
                           '     '");
                break;
            case "2":
                Console.WriteLine(@"
      \/)/)
    _'  oo(_.-. 
  /'.     .---'
/'-./    (
)     ; __\
\_.'\ : __|
     )  _/
    (  (,.
     '-.-'
");
                break;
            case "3":
                Console.WriteLine(@"
    _______       __
 /   ------.   / ._`_
|  /         ~--~    \
| |             __    `.____________________ _^-----^
| |  I=|=======/--\=========================| o o o |
\ |  I=|=======\__/=========================|_o_o_o_|
 \|                   /                       ~    ~
   \       .---.    .
     -----'     ~~''
");
                break;
            default:
                Console.WriteLine("Please input a valid option.");
                break;
        }
        Console.WriteLine("Credits: www.asciiart.eu");
    }
}
