using System;
using System.Collections.Generic;
using System.Linq;

public class RandomNumberGenerator
{
    private Random rand = new Random();


    public List<int> GenerateRandomList(int maxInt, int length)
    {
        if (length > maxInt + 1)
            throw new ArgumentException("Length cannot be greater than the range of unique numbers available.");

        var result = new HashSet<int>();
        Random rand = new Random();

        while (result.Count < length)
        {
            int num = rand.Next(0, maxInt);
            result.Add(num); 
        }

        return result.ToList();
    }



    // Given an integer, say 5, it returns a range of 0-4, but randomized in a list e.g. [4,2,0,1,3]
    public List<int> GetRandomizedListFull(int count)
    {
        List<int> numbers = new List<int>();
        for (int i = 0; i < count; i++)
        {
            numbers.Add(i);
        }

        // Shuffle using Fisher-Yates algorithm
        for (int i = 0; i < numbers.Count; i++)
        {
            int randIndex = UnityEngine.Random.Range(i, numbers.Count);
            int temp = numbers[i];
            numbers[i] = numbers[randIndex];
            numbers[randIndex] = temp;
        }

        return numbers;
    }
}
