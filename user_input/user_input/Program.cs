using System;

class Program
{
    static void Main()
    {
        int[] marks = new int[3];

        for (int i = 0; i < marks.Length; i++)
        {
            Console.Write($"Enter mark {i + 1}: ");
            marks[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nMarks entered:");

        foreach (int mark in marks)
        {
            Console.WriteLine(mark);
        }
    }
}