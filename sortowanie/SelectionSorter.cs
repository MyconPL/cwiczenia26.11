namespace sortowanie;

public class SelectionSorter
{
    private readonly int[] _numbers = new int[10];

    public void ReadNumbers()
    {
        Console.WriteLine("Podaj 10 liczb:");

        for (var index = 0; index < _numbers.Length; index++)
        {
            while (true)
            {
                Console.Write($"Liczba {index + 1}: ");
                if (int.TryParse(Console.ReadLine(), out _numbers[index]))
                {
                    break;
                }

                Console.WriteLine("Nieprawidłowa wartość. Podaj liczbę całkowitą.");
            }
        }
    }

    public void SortDescending()
    {
        for (var position = 0; position < _numbers.Length - 1; position++)
        {
            var maximumIndex = FindMaximumIndex(position);
            (_numbers[position], _numbers[maximumIndex]) = (_numbers[maximumIndex], _numbers[position]);
        }
    }

    public void DisplayNumbers()
    {
        Console.WriteLine("Tablica posortowana malejąco:");
        foreach (var number in _numbers)
        {
            Console.WriteLine(number);
        }
    }

    private int FindMaximumIndex(int startIndex)
    {
        var maximumIndex = startIndex;

        for (var index = startIndex + 1; index < _numbers.Length; index++)
        {
            if (_numbers[index] > _numbers[maximumIndex])
            {
                maximumIndex = index;
            }
        }

        return maximumIndex;
    }
}
