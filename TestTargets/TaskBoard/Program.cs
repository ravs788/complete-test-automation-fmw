namespace TestTargets.TaskBoard;

public static class Program
{
    public static async Task Main()
    {
        await using var board = await BoardHost.StartAsync();
        Console.WriteLine($"Task board: {board.BaseUrl} (Ctrl+C to stop)");
        await board.WaitForShutdownAsync();
    }
}
