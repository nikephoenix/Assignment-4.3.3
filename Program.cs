// See https://aka.ms/new-console-template for more information


// Write a program in C# Sharp to print all unique elements in an array.


// Test Data :
// Input the number of elements to be stored in the array :3
// Input 3 elements in the array :
// element - 0 : 1
// element - 1 : 5
// element - 2 : 1
// Expected Output :
// The unique elements found in the array are : 5


using System;
using System.Collections.Generic; // Needed for Dictionary

public class UniqueElements
{
    static void Main()
    {
        // Step 1: Ask the user how many elements they want in the array
        Console.Write("Input the number of elements to be stored in the array: ");
        int n = Convert.ToInt32(Console.ReadLine());

        // Step 2: Create the array
        int[] arr = new int[n];

        // Step 3: Fill the array with user input
        Console.WriteLine("Input {0} elements in the array: ", n);
        for (int i = 0; i < n; i++)
        {
            Console.Write("element - {0} : ", i);
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Step 4: Create a dictionary to count frequency of each element
        Dictionary<int, int> frequency = new Dictionary<int, int>();

        // Step 5: Count how many times each element appears
        foreach (int num in arr)
        {
            if (frequency.ContainsKey(num))
            {
                // If the number is already in the dictionary, increase its count
                frequency[num]++;
            }
            else
            {
                // If the number is not in the dictionary, add it with count 1
                frequency[num] = 1;
            }
        }

        // Step 6: Print only those elements that appeared exactly once
        Console.WriteLine("\nThe unique elements found in the array are:");
        foreach (var kvp in frequency)
        {
            if (kvp.Value == 1) // frequency of 1 means "unique"
            {
                Console.WriteLine(kvp.Key);
            }
        }
    }
}
