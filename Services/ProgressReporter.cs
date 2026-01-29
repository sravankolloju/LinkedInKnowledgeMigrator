namespace LinkedInKnowledgeMigrator.Services;

public class ProgressReporter
{
    private readonly int _total;

    public ProgressReporter(int total)
    {
        _total = total;
    }

    public void Report(int completed)
    {
        double percent = (double)completed / _total * 100;

        Console.CursorLeft = 0;
        Console.Write($"Progress: {completed}/{_total}  ({percent:0.0}%)");
    }

    public void Done()
    {
        Console.WriteLine();
    }
}
