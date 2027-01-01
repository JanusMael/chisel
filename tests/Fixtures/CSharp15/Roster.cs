namespace CSharp15;

public class Roster
{
    // Arguments for the collection, `with(...)`, came with C# 15.
    public List<string> Names { get; } = [with(capacity: 8), "Ada", "Grace"];
}
