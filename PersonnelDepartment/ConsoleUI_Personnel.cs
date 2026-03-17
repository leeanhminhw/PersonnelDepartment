using Application;
using Domain;

namespace ConsoleApp;

public class PersonnelConsoleUI
{
    private readonly PersonnelUseCase _useCase;

    public PersonnelConsoleUI(PersonnelUseCase useCase)
    {
        _useCase = useCase;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== PERSONNEL MANAGEMENT ===");
            Console.WriteLine("1. View all (basic info)");
            Console.WriteLine("2. View by Id (full info)");
            Console.WriteLine("3. Create");
            Console.WriteLine("4. Update");
            Console.WriteLine("5. Delete");
            Console.WriteLine("0. Exit");

            Console.Write("Choose: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewAll(); break;
                case "2": ViewById(); break;
                case "3": Create(); break;
                case "4": Update(); break;
                case "5": Delete(); break;
                case "0": return;
            }
        }
    }

    // VIEW ALL
    private void ViewAll()
    {
        var list = _useCase.RetrievePeople();

        Console.WriteLine("\n--- BASIC INFO ---");
        foreach (var p in list)
        {
            Console.WriteLine(
                $"ID: {p.Id} | Name: {p.FirstName} {p.LastName} | Dept: {p.Department?.Name}"
            );
        }
    }

    //VIEW BY ID: 
    private void ViewById()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine()!);

        var p = _useCase.RetrievePerson(id);

        if (p == null)
        {
            Console.WriteLine("Not found");
            return;
        }

        Console.WriteLine("\n--- FULL INFO ---");
        Console.WriteLine($"ID: {p.Id}");
        Console.WriteLine($"First Name: {p.FirstName}");
        Console.WriteLine($"Middle Name: {p.MiddleName}");
        Console.WriteLine($"Last Name: {p.LastName}");
        Console.WriteLine($"Date of Birth: {p.DateOfBirth:yyyy-MM-dd}");
        Console.WriteLine($"Email: {p.Email}");
        Console.WriteLine($"Mobile: {p.Mobile}");
        Console.WriteLine($"Address: {p.Address}");

        if (p.Department != null)
        {
            Console.WriteLine($"Department Id: {p.Department.Id}");
            Console.WriteLine($"Department Name: {p.Department.Name}");
            Console.WriteLine($"Department Description: {p.Department.Description}");
        }
        else
        {
            Console.WriteLine("Department: None");
        }
    }

    private void Create()
    {
        var p = new Personnel();

        Console.Write("Id: ");
        p.Id = int.Parse(Console.ReadLine()!);

        Console.Write("First Name: ");
        p.FirstName = Console.ReadLine()!;

        Console.Write("Middle Name: ");
        p.MiddleName = Console.ReadLine()!;

        Console.Write("Last Name: ");
        p.LastName = Console.ReadLine()!;

        Console.Write("Date of Birth (yyyy-MM-dd): ");
        p.DateOfBirth = DateTime.Parse(Console.ReadLine()!);

        Console.Write("Email: ");
        p.Email = Console.ReadLine()!;

        Console.Write("Mobile: ");
        p.Mobile = Console.ReadLine()!;

        Console.Write("Address: ");
        p.Address = Console.ReadLine()!;

        Console.Write("Department Id: ");
        int deptId = int.Parse(Console.ReadLine()!);

        Console.Write("Department Name: ");
        string deptName = Console.ReadLine()!;

        Console.Write("Department Description: ");
        string deptDesc = Console.ReadLine()!;

        p.Department = new Department
        {
            Id = deptId,
            Name = deptName,
            Description = deptDesc
        };

        _useCase.CreatePerson(p);

        Console.WriteLine("Created successfully!");
    }

    private void Update()
    {
        Console.Write("Enter Id to update: ");
        int id = int.Parse(Console.ReadLine()!);

        var existing = _useCase.RetrievePerson(id);
        if (existing == null)
        {
            Console.WriteLine("Not found");
            return;
        }

        var p = new Personnel { Id = id };

        Console.Write($"First Name ({existing.FirstName}): ");
        var input = Console.ReadLine();
        p.FirstName = string.IsNullOrWhiteSpace(input) ? existing.FirstName : input;

        Console.Write($"Middle Name ({existing.MiddleName}): ");
        input = Console.ReadLine();
        p.MiddleName = string.IsNullOrWhiteSpace(input) ? existing.MiddleName : input;

        Console.Write($"Last Name ({existing.LastName}): ");
        input = Console.ReadLine();
        p.LastName = string.IsNullOrWhiteSpace(input) ? existing.LastName : input;

        Console.Write($"Date of Birth ({existing.DateOfBirth:yyyy-MM-dd}): ");
        input = Console.ReadLine();
        p.DateOfBirth = string.IsNullOrWhiteSpace(input)
            ? existing.DateOfBirth
            : DateTime.Parse(input);

        Console.Write($"Email ({existing.Email}): ");
        input = Console.ReadLine();
        p.Email = string.IsNullOrWhiteSpace(input) ? existing.Email : input;

        Console.Write($"Mobile ({existing.Mobile}): ");
        input = Console.ReadLine();
        p.Mobile = string.IsNullOrWhiteSpace(input) ? existing.Mobile : input;

        Console.Write($"Address ({existing.Address}): ");
        input = Console.ReadLine();
        p.Address = string.IsNullOrWhiteSpace(input) ? existing.Address : input;

        // Department
        Console.Write($"Department Id ({existing.Department?.Id}): ");
        input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            p.Department = existing.Department;
        }
        else
        {
            int deptId = int.Parse(input);

            Console.Write("Department Name: ");
            string deptName = Console.ReadLine()!;

            Console.Write("Department Description: ");
            string deptDesc = Console.ReadLine()!;

            p.Department = new Department
            {
                Id = deptId,
                Name = deptName,
                Description = deptDesc
            };
        }

        _useCase.UpdatePerson(p);

        Console.WriteLine("Updated successfully!");
    }

    private void Delete()
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine()!);

        _useCase.DeletePerson(id);
    }
}