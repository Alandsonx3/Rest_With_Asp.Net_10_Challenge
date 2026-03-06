using APILibrary.Data.DTO;

namespace APILibrary.Services
{
    public interface IPersonService
    {
        public PersonDTO Create(PersonDTO person);
        public PersonDTO FindById(long id);
        public PersonDTO Update(PersonDTO person);
        public bool Delete(long id);
        public List<PersonDTO> FindAll();
    }
}
