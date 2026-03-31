namespace StudentPickerBetter.Models;

public class Classroom
{
    public string Name { get; set; }
    public List<Student> Students { get; set; } = new();
}