namespace PerQytetin.Api.Data.Reporting;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
