namespace TempestAutopark.Core.Models;

public sealed class LookupItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public override string ToString() => Name;
}
