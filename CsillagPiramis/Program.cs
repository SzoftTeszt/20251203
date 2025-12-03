using System.Drawing;
using System.Security.Principal;

Console.Write("Add meg mekkora piramist szeretnél: ");
int n = int.Parse(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Green;
for (int i = 1; i <= n; i++) 
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
    
