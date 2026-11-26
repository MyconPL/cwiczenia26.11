using sortowanie;

class Program
{
    static void Main(string[] args)
    {
        var sorter = new SelectionSorter();
        sorter.ReadNumbers();
        sorter.SortDescending();
        sorter.DisplayNumbers();
    }
}