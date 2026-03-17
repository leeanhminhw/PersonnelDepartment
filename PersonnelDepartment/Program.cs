using Application;
using DataAccess;
using Domain;

namespace ConsoleApp;

internal class Program
{
    static void Main(string[] args)
    {
        var dataStore = new DataStore();

        Seed(dataStore);

        var repository = new Repository(dataStore);
        var useCase = new PersonnelUseCase(repository);
        var ui = new PersonnelConsoleUI(useCase);

        ui.Run();
    }

    private static void Seed(DataStore dataStore)
    {
        // Departments
        var it = new Department
        {
            Id = 1,
            Name = "IT",
            Description = "Technology Department"
        };

        var hr = new Department
        {
            Id = 2,
            Name = "HR",
            Description = "Human Resources"
        };

        var finance = new Department
        {
            Id = 3,
            Name = "Finance",
            Description = "Finance Department"
        };

        // Personnel
        var p1 = new Personnel
        {
            Id = 1,
            FirstName = "An",
            LastName = "Nguyen",
            Email = "an@gmail.com",
            Mobile = "0123",
            Department = it
        };

        var p2 = new Personnel
        {
            Id = 2,
            FirstName = "Binh",
            LastName = "Tran",
            Email = "binh@gmail.com",
            Mobile = "0456",
            Department = hr
        };

        var p3 = new Personnel
        {
            Id = 3,
            FirstName = "Cuong",
            LastName = "Le",
            Email = "cuong@gmail.com",
            Mobile = "0789",
            Department = finance
        };

        // Add Departments
        dataStore.Departments.Add(it);
        dataStore.Departments.Add(hr);
        dataStore.Departments.Add(finance);

        // Add Personnel
        dataStore.People.Add(p1);
        it.People.Add(p1);

        dataStore.People.Add(p2);
        hr.People.Add(p2);

        dataStore.People.Add(p3);
        finance.People.Add(p3);
    }
}