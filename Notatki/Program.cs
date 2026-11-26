class Program
{
    static void Main(string[] args)
    {
        var note1 = new Notatka("Plan na weekend","W sobotę wybrać się na wycieczkę rowerową.");
        var note2 = new Notatka("Lista zakupów", "Kupić chleb, mleko i jabłka.");

        Console.WriteLine("\nPierwsza notatka:");
        note1.Display();
        note2.DisplayDiagnostics();

        Console.WriteLine("\nDruga notatka:");
        note2.Display();
        note2.DisplayDiagnostics();
    }
}