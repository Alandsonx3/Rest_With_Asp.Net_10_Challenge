using APILibrary.Data.Converter.Implementation;
using APILibrary.Data.DTO;
using APILibrary.Domain.Entities;
using APILibrary.Domain.Repositories;

namespace APILibrary.Services.ImplementationService
{
    public class PersonService : IPersonService
    {
        private IRepository<Person> _repositoryPerson;
        private readonly PersonConverter _converter;

        public PersonService(IRepository<Person> repositoryPerson)
        {
            _repositoryPerson = repositoryPerson;
            _converter = new PersonConverter();
        }
        public List<PersonDTO> FindAll()
        {
            return _converter.ParseList(_repositoryPerson.FindAll());
        }

        public PersonDTO FindById(long id)
        {
            return _converter.Parse(_repositoryPerson.FindById((int)id));
        }

        public PersonDTO Create(PersonDTO person)
        {
            var entity = _converter.Parse(person);
            entity = _repositoryPerson.Create(entity);
            return _converter.Parse(entity);
        }

        public bool Delete(long id)
        {
            return _repositoryPerson.Delete((int)id);
        }


        public PersonDTO Update(PersonDTO person)
        {
            var entity = _converter.Parse(person);
            entity = _repositoryPerson.Update(entity);
            return _converter.Parse(entity);
        }
    }
}
