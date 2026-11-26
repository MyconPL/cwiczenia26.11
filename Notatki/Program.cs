class Program
{
    static void Main(string[] args)
    {
        var note1 = new Notatka("Plan na weekend","Trip na princok, spakowac jabole itd.");
        var note2 = new Notatka("Lista zakupów", "Jabole, cola, energetyki.");

        Console.WriteLine("\nPierwsza notatka:");
        note1.Display();
        note2.DisplayDiagnostics();

        Console.WriteLine("\nDruga notatka:");
        note2.Display();
        note2.DisplayDiagnostics();
    }
}
