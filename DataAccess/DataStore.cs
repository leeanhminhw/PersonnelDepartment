using Domain;

namespace DataAccess;

public class DataStore
{
    public List<Personnel> People { get; } = new();
    public List<Department> Departments { get; } = new();
}