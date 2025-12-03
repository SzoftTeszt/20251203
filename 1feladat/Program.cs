// See https://aka.ms/new-console-template for more information

double a = 5.0;

Console.WriteLine("double.MinValue: " + double.MinValue);
Console.WriteLine("double.MaxValue: " + double.MaxValue);
Console.WriteLine("double.Epsilon:  " + double.Epsilon);

Console.WriteLine();
//2 feladat
a = 0.1 + 0.2;
double t = 0.0005;
Console.WriteLine("a (normál) = " + a);
Console.WriteLine("a (normál) = " + a.ToString("R"));
Console.WriteLine(Math.Abs(a-0.3)<t);

//3 feladat
double d = 1 / 3.0;
Console.WriteLine("1/3 double " + d);
float f = 1f / 3.0f;
Console.WriteLine("1/3 float " + f);

Console.WriteLine("d-f"+(d-f).ToString());

//4 feladat
Console.WriteLine("4 feladat");
d = 1.0 /3.0;
decimal p = 1.0m /3.0m;
Console.WriteLine("d= " + d.ToString("R"));
Console.WriteLine("p= " + p.ToString("R"));

//5 feladat
Console.WriteLine("5 feladat");
Console.WriteLine("Írj be egy tört számot: ");
d= double.Parse(Console.ReadLine());
Console.WriteLine("A bevitt szám: " + d.ToString("0.0000"));
Console.WriteLine("Math.round(2): "+Math.Round(d,2));
Console.WriteLine("Math.Floor   : " + Math.Floor(d));
Console.WriteLine("Math.Ceiling : " + Math.Ceiling(d));