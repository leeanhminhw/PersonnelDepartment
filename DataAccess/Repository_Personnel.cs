using Domain;

namespace DataAccess;

public class Repository
{
    private readonly DataStore _dataStore;

    public Repository(DataStore dataStore)
    {
        _dataStore = dataStore;
    }

    // READ ALL
    public List<Personnel> RetrievePeople()
    {
        return _dataStore.People.ToList();
    }

    // READ ONE
    public Personnel? RetrievePerson(int id)
    {
        return _dataStore.People.FirstOrDefault(p => p.Id == id);
    }

    // CREATE
    public void CreatePerson(Personnel p)
    {
        if (_dataStore.People.Any(x => x.Id == p.Id))
            throw new InvalidOperationException("Person already exists");

        _dataStore.People.Add(p);

        if (p.Department != null)
        {
            var dept = _dataStore.Departments.FirstOrDefault(d => d.Id == p.Department.Id);
            if (dept == null)
            {
                _dataStore.Departments.Add(p.Department);
                dept = p.Department;
            }
            dept.People.Add(p);
        }
    }

    // UPDATE
    public void UpdatePerson(Personnel p)
    {
        var existing = _dataStore.People.FirstOrDefault(x => x.Id == p.Id);
        if (existing == null)
            throw new InvalidOperationException("Person not found");

        existing.FirstName = p.FirstName;
        existing.MiddleName = p.MiddleName;
        existing.LastName = p.LastName;
        existing.Email = p.Email;
        existing.Mobile = p.Mobile;
        existing.Address = p.Address;
        existing.DateOfBirth = p.DateOfBirth;

        // xử lý đổi department
        if (existing.Department?.Id != p.Department?.Id)
        {
            if (existing.Department != null)
            {
                var oldDept = _dataStore.Departments.FirstOrDefault(d => d.Id == existing.Department.Id);
                oldDept?.People.Remove(existing);
            }

            if (p.Department != null)
            {
                var newDept = _dataStore.Departments.FirstOrDefault(d => d.Id == p.Department.Id);
                if (newDept == null)
                {
                    _dataStore.Departments.Add(p.Department);
                    newDept = p.Department;
                }

                newDept.People.Add(existing);
                existing.Department = newDept;
            }
            else
            {
                existing.Department = null;
            }
        }
    }

    // DELETE
    public void DeletePerson(int id)
    {
        var existing = _dataStore.People.FirstOrDefault(x => x.Id == id);
        if (existing == null) return;

        _dataStore.People.Remove(existing);

        if (existing.Department != null)
        {
            var dept = _dataStore.Departments.FirstOrDefault(d => d.Id == existing.Department.Id);
            dept?.People.Remove(existing);
        }
    }
}