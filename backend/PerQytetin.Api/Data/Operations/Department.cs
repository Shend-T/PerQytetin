namespace PerQytetin.Api.Data.Operations;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;

    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}
