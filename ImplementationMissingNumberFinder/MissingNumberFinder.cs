using System.Collections.Generic;
public class MissingNumberFinder : NumberData, IMissingNumberFinder
{
    private SortedSet<int> _numberSet;

    public MissingNumberFinder(int[] numbers) : base(numbers)
    {
        _numberSet = new SortedSet<int>(Numbers);
    }

    public int GetMissingNumber()
    {
        int previousNumber = _numberSet.Min;
        foreach (int number in _numberSet)
        {
            if (number - previousNumber > 1)
                return previousNumber + 1;
            previousNumber = number;
        }
        return -1; // Should never happen if the input is valid.
    }

}