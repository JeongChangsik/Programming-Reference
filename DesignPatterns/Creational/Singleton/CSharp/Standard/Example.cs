using System;
public sealed class GameManager : Singleton<GameManager>
{
    private GameManager() { }
    public void StartGame() => Console.WriteLine("Game Start");
}
public static class Example
{
    public static void Main()
    {
        var a = GameManager.Instance;
        var b = GameManager.Instance;
        if (!ReferenceEquals(a, b)) throw new Exception("Singleton failed");
        a.StartGame();
    }
}
