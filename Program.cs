using System;



Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(@"
 ▄████████  ▄██████▄   ▄██████▄   ▄█               ▄████████    ▄███████▄    ▄███████▄ 
███    ███ ███    ███ ███    ███ ███              ███    ███   ███    ███   ███    ███ 
███    █▀  ███    ███ ███    ███ ███              ███    ███   ███    ███   ███    ███ 
███        ███    ███ ███    ███ ███              ███    ███   ███    ███   ███    ███ 
███        ███    ███ ███    ███ ███            ▀███████████ ▀█████████▀  ▀█████████▀  
███    █▄  ███    ███ ███    ███ ███              ███    ███   ███          ███        
███    ███ ███    ███ ███    ███ ███▌    ▄        ███    ███   ███          ███        
████████▀   ▀██████▀   ▀██████▀  █████▄▄██        ███    █▀   ▄████▀       ▄████▀      
                                 ▀                                                     
");
Console.ResetColor();

Console.WriteLine(@"
Choose one:
1) option 1
2) option 2
3) option 3
Your choice: 
");
string? choice1 = Console.ReadLine();
if (choice1 == "1") PlaceholderFunc();
else if (choice1 == "2") PlaceholderFunc2();
else if (choice1 == "3") PlaceholderFunc3();
else Console.WriteLine("goodbye");


static void PlaceholderFunc()
{
     Console.WriteLine("this is a placeholder for choice 1");
}
static void PlaceholderFunc2()
{
     Console.WriteLine("This is a placeholder for choice 2");
}
static void PlaceholderFunc3()
{
     Console.WriteLine("This is a placeholder for choice 3!!!");
}