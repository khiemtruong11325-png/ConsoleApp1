using System;
using System.Linq;

Bai1();
Bai2();
Bai3();
Bai4();
Bai5();
Bai6();
Bai7();
Bai8();
Bai9();
Bai10();
Bai11();
Bai12();
Bai13();
Bai14();
Bai15();
Bai16();
Bai17();
Bai18();
Bai19();
Bai20();
Bai21();
Bai22();
Bai23();
Bai24();

void Bai1()
{
    Console.WriteLine("Hello:");
    Console.WriteLine("Alexandra Abramov");
}

void Bai2()
{
    Console.WriteLine(10 + 20);
}

void Bai3()
{
    Console.WriteLine(20 / 5);
}

void Bai4()
{
    Console.WriteLine(-1 + 4 * 6);
    Console.WriteLine((35 + 5) % 7);
    Console.WriteLine(14 + -4 * 6 / 11);
    Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);
}

void Bai5()
{
    int a = 5, b = 6;
    int temp = a;
    a = b;
    b = temp;

    Console.WriteLine($"First: {a}");
    Console.WriteLine($"Second: {b}");
}

void Bai6()
{
    int a = 2, b = 3, c = 6;
    Console.WriteLine($"{a} x {b} x {c} = {a * b * c}");
}

void Bai7()
{
    int a = 25, b = 4;

    Console.WriteLine($"{a} + {b} = {a + b}");
    Console.WriteLine($"{a} - {b} = {a - b}");
    Console.WriteLine($"{a} * {b} = {a * b}");
    Console.WriteLine($"{a} / {b} = {a / b}");
    Console.WriteLine($"{a} % {b} = {a % b}");
}

void Bai8()
{
    int n = 5;
    for (int i = 0; i <= 10; i++)
    {
        Console.WriteLine($"{n} * {i} = {n * i}");
    }
}

void Bai9()
{
    int a = 10, b = 15, c = 20, d = 30;
    Console.WriteLine($"Average = {(a + b + c + d) / 4}");
}

void Bai10()
{
    int x = 5, y = 6, z = 7;
    Console.WriteLine((x + y) * z);
    Console.WriteLine(x * y + y * z);
}

void Bai11()
{
    int age = 25;
    Console.WriteLine($"You look older than {age}");
}

void Bai12()
{
    int n = 25;
    Console.WriteLine($"{n} {n} {n} {n}");
    Console.WriteLine($"{n}{n}{n}{n}");
    Console.WriteLine($"{n} {n} {n} {n}");
    Console.WriteLine($"{n}{n}{n}{n}");
}

void Bai13()
{
    int n = 5;
    Console.WriteLine($"{n}{n}{n}");
    Console.WriteLine($"{n} {n}");
    Console.WriteLine($"{n} {n}");
    Console.WriteLine($"{n} {n}");
    Console.WriteLine($"{n}{n}{n}");
}

void Bai14()
{
    double c = 30;
    Console.WriteLine($"Kelvin = {c + 273}");
    Console.WriteLine($"Fahrenheit = {c * 9 / 5 + 32}");
}

void Bai15()
{
    string str = "w3resource";
    Console.WriteLine(str.Remove(1, 1));
    Console.WriteLine(str.Remove(str.Length - 1));
    Console.WriteLine(str.Remove(0, 1));
}

void Bai16()
{
    string s = "w3resource";
    string result = s[s.Length - 1] + s.Substring(1, s.Length - 2) + s[0];
    Console.WriteLine(result);
}

void Bai17()
{
    string s = "Hello";
    Console.WriteLine(s[0] + s + s[0]);
}

void Bai18()
{
    int a = -5, b = 25;
    Console.WriteLine((a < 0 && b > 0) || (a > 0 && b < 0));
}

void Bai19()
{
    int a = 5, b = 5;
    if (a == b)
        Console.WriteLine((a + b) * 3);
    else
        Console.WriteLine(a + b);
}

void Bai20()
{
    int a = 10, b = 5;
    int diff = Math.Abs(a - b);

    if (a > b)
        Console.WriteLine(diff * 2);
    else
        Console.WriteLine(diff);
}

void Bai21()
{
    int a = 20, b = 5;
    Console.WriteLine(a == 20 || b == 20 || a + b == 20);
}

void Bai22()
{
    int n = 25;
    Console.WriteLine(Math.Abs(n - 100) <= 20 || Math.Abs(n - 200) <= 20);
}

void Bai23()
{
    string s = "WRITE A C# PROGRAM";
    Console.WriteLine(s.ToLower());
}

void Bai24()
{
    string s = "Write a C# Sharp Program to display the following pattern";
    string longest = s.Split(' ').OrderByDescending(x => x.Length).First();
    Console.WriteLine(longest);
}
