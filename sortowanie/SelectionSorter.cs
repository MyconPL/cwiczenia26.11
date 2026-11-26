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

}
