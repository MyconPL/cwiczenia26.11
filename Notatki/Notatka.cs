class Notatka
{
    private static int noteCounter;
    private int identifier;
    protected string title;
    protected string content;

    public Notatka(string title, string content)
    {
        noteCounter++;
        identifier = noteCounter;
        this.title = title;
        this.content = content;
    }

    public void Display()
    {
        Console.WriteLine($"Tytuł: {title}");
        Console.WriteLine($"Treść: {content}");
    }

    public void DisplayDiagnostics()
    {
        Console.WriteLine($"Licznik notatek: {noteCounter}; Identyfikator: {identifier}; Tytuł: {title}; Treść: {content}");
    }
}