namespace TaskFlow.Models;

public class User
{

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}