using System;

public class Introduction
{
    public static void Main(string[] args)
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your weight: ");
        double weight = Convert.ToDouble(Console.ReadLine());

        Console.Write("Is your weight correct? (true/false): ");
        bool trueWeight = Convert.ToBoolean(Console.ReadLine());

        Console.WriteLine($"Your name is {name}. You are {age} years old. Your weight is {weight:F2} kg. Is your weight correct? {trueWeight}");
    }
}