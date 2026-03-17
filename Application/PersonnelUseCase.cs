using DataAccess;
using Domain;

namespace Application;

public class PersonnelUseCase
{
    private readonly Repository _repository;

    public PersonnelUseCase(Repository repository)
    {
        _repository = repository;
    }

    public List<Personnel> RetrievePeople() => _repository.RetrievePeople();

    public Personnel? RetrievePerson(int id) => _repository.RetrievePerson(id);

    public void CreatePerson(Personnel p) => _repository.CreatePerson(p);

    public void UpdatePerson(Personnel p) => _repository.UpdatePerson(p);

    public void DeletePerson(int id) => _repository.DeletePerson(id);
}