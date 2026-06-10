// Robert Montgomery
// MMO RPG Leaderboard Sorting
// Date: 6/9/2026

using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("====================================");
        Console.WriteLine(" MMO RPG Dungeon Leaderboard Sort ");
        Console.WriteLine("====================================");

        // Dataset sizes required by the assignment
        int[] datasetSizes = { 10, 100, 1000 };

        foreach (int size in datasetSizes)
        {
            Console.WriteLine($"\nTesting {size} Players");

            // Generate random dungeon completion times
            int[] originalScores = GenerateDungeonTimes(size);

            // Create copies so both algorithms sort the same data
            int[] insertionArray = (int[])originalScores.Clone();
            int[] selectionArray = (int[])originalScores.Clone();

            // Time Insertion Sort
            double insertionTime = TimeSort(() =>
            {
                InsertionSort(insertionArray);
            });

            // Time Selection Sort
            double selectionTime = TimeSort(() =>
            {
                SelectionSort(selectionArray);
            });

            Console.WriteLine($"Insertion Sort: {insertionTime:F6} seconds");
            Console.WriteLine($"Selection Sort: {selectionTime:F6} seconds");

            // Print sorted arrays only if dataset is less than 100
            if (size < 100)
            {
                Console.WriteLine("\nOriginal Dungeon Times:");
                PrintArray(originalScores);

                Console.WriteLine("\nInsertion Sort Results:");
                PrintArray(insertionArray);

                Console.WriteLine("\nSelection Sort Results:");
                PrintArray(selectionArray);
            }
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // Generates random dungeon completion times
    static int[] GenerateDungeonTimes(int size)
    {
        Random random = new Random();
        int[] times = new int[size];

        for (int i = 0; i < size; i++)
        {
            // Dungeon completion times between 300 and 3600 seconds
            times[i] = random.Next(300, 3601);
        }

        return times;
    }

    // Measures only the sorting time
    static double TimeSort(Action sortMethod)
    {
        Stopwatch stopwatch = new Stopwatch();

        stopwatch.Start();
        sortMethod();
        stopwatch.Stop();

        return stopwatch.Elapsed.TotalSeconds;
    }

    // Insertion Sort Algorithm
    static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int currentValue = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > currentValue)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = currentValue;
        }
    }

    // Selection Sort Algorithm
    static void SelectionSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            int smallestIndex = i;

            for (int j = i + 1; j < array.Length; j++)
            {
                if (array[j] < array[smallestIndex])
                {
                    smallestIndex = j;
                }
            }

            int temp = array[i];
            array[i] = array[smallestIndex];
            array[smallestIndex] = temp;
        }
    }

    // Displays array contents
    static void PrintArray(int[] array)
    {
        foreach (int value in array)
        {
            Console.Write(value + " ");
        }

        Console.WriteLine();
    }
}