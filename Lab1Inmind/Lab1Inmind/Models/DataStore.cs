namespace Lab1Inmind.Models;

public static class DataStore
{
    public static List<Student> Students = new()
    {
        new Student { Id = 1, Name = "Hussein", Email = "huss@inmind.ai" },
        new Student { Id = 2, Name = "Andrea", Email = "andre@inmind.ai" }
    };
}
