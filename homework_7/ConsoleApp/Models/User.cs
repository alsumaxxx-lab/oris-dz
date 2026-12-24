namespace ConsoleApp.Models;

public class User
{
    public string Name { get; set; }
    public string Group { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; }

    public User(string name, string group, int age, bool isActive)
    {
        Name = name;
        Group = group;
        Age = age;
        IsActive = isActive;
    }
}
