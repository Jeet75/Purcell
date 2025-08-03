using System;
class MissingNumberFinderApp
{
    public static void Main(string[] args)
    {

        /*as the focus is providing a solution to find the missing number in a given array, I have not created any fancy stuff to take input from
         from the user. Just using few hard coded examples to test the actual solution. */
        int[] input1 = { 3, 0, 1 };
        int[] input2 = { 9, 6, 4, 2, 3, 5, 7, 0, 1 };
        int[] input3 = { -9, -6, -4, -2, -3, -5, -7, 0, -1 };
        int[] input4 = { 29, 26, 24, 22, 23, 25, 27, 20, 21 };
        int[] input5 = { 109, 106, 104, 102, 103, 105, 107, 100, 101 };

        IMissingNumberFinder finder1 = new MissingNumberFinder(input1); 
        IMissingNumberFinder finder2 = new MissingNumberFinder(input2);
        IMissingNumberFinder finder3 = new MissingNumberFinder(input3);
        IMissingNumberFinder finder4 = new MissingNumberFinder(input4);
        IMissingNumberFinder finder5 = new MissingNumberFinder(input5);

        IPrintNumberData printNumData = new PrintNumberData();

        Console.WriteLine($"Missing number in [{printNumData.Print(input1)}]: {finder1.GetMissingNumber()}");
        Console.WriteLine($"Missing number in [{printNumData.Print(input2)}]: {finder2.GetMissingNumber()}");
        Console.WriteLine($"Missing number in [{printNumData.Print(input3)}]: {finder3.GetMissingNumber()}");
        Console.WriteLine($"Missing number in [{printNumData.Print(input4)}]: {finder4.GetMissingNumber()}");
        Console.WriteLine($"Missing number in [{printNumData.Print(input5)}]: {finder5.GetMissingNumber()}");
    }
}