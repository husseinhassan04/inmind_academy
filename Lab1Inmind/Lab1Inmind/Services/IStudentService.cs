namespace Lab1Inmind.Services;

public interface IStudentService
{
    List<Student> GetAll();
    Student GetById(int id);
    List<Student> SearchByName(string value);
    Student ChangeName(int id, string name);
    Student DeleteStudent(int id);

}