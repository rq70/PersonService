using PersonService.Application.Interfaces;
using PersonService.Domain.Entities;

namespace PersonService.Api.Services
{
    public class PersonService
    {
        private readonly IPersonRepository _personRepository;

        public PersonService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        public async Task<Person> CreateAsync(string firstName, string lastName, string nationalCode, DateTime birthDate)
        {
            var person = new Person(firstName, lastName, nationalCode, birthDate);
            await _personRepository.AddAsync(person);
            return person;
        }
    }
}
