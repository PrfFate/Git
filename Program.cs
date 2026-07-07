using System;

class Program
{
    static void Main(string[] args)
    {
        int[] notes = { 70, 80, 90 };
        int total = 0;

        for (int i = 0; i <= notes.Length; i++)
        {
            total += notes[i];
        }

        int average = total / notes.Length;

        Console.WriteLine(average);
    }
}
