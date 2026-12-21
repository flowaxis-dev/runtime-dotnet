Console.WriteLine(Greeting.For("FlowAxis"));

public static class Greeting
{
    public static string For(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return "Hello " + name.Trim();
    }
}
