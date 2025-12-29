using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using PersonService.Api.Protos;
using PersonService.Application.Interfaces;
using PersonService.Domain.Entities;

namespace PersonService.Api.Services
{
    public class PersonGrpcService : Protos.PersonService.PersonServiceBase
    {
        private static readonly Dictionary<string, PersonResponse> _store = new();
        private readonly IPersonRepository _repository;
        public PersonGrpcService(IPersonRepository repository)
        {
            _repository = repository;
        }

        public override async Task<PersonResponse> Create(CreatePersonRequest request, ServerCallContext context)
        {
            var person = new Person(request.FirstName, request.LastName, request.NationalCode, request.BirthDate.ToDateTime());
            await _repository.AddAsync(person);
            return new PersonResponse
            {
                Id = person.Id.ToString(),
                FirstName = person.FirstName,
                LastName = person.LastName,
                NationalCode = person.NationalCode,
                BirthDate = request.BirthDate
            };
        }

        public override async Task GetAll(GetAllPersonsRequest request, IServerStreamWriter<GetAllPersonsResponse> responseStream, ServerCallContext context)
        {
            var persons = await _repository.GetAllAsync();
            var response = new GetAllPersonsResponse();

            foreach (var item in persons)
            {

                response.Person.Add(new PersonResponse
                {
                    Id = item.Id.ToString(),
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    NationalCode = item.NationalCode,
                    BirthDate = Timestamp.FromDateTime(item.BirthDate.ToUniversalTime())
                });

                await responseStream.WriteAsync(response);
            }
        }

        public override async Task<PersonResponse> GetById(GetPersonRequest request, ServerCallContext context)
        {
            var id = Guid.Parse(request.Id);
            var person = await _repository.GetByIdAsync(id);
            if(person == null) throw new RpcException(new Status(StatusCode.NotFound,"Item Not Found"));
            return new PersonResponse
            {
                Id = person.Id.ToString(),
                FirstName = person.FirstName,
                LastName = person.LastName,
                NationalCode = person.NationalCode,
                BirthDate = Timestamp.FromDateTime(person.BirthDate.ToUniversalTime())
            };
        }

        public override async Task<Empty> Update(UpdatePersonRequest request, ServerCallContext context)
        {
            var id = Guid.Parse(request.Id);
            var person = await _repository.GetByIdAsync(id);

            if (person == null)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, "Person not found")
                );
            }

            person.Update(
                request.FirstName,
                request.LastName,
                request.BirthDate.ToDateTime()
            );

            await _repository.UpdateAsync(person);

            return new Empty();
        }

        public override Task<Empty> Delete(DeletePersonRequest request, ServerCallContext context)
        {
            if (!_store.Remove(request.Id)) throw new RpcException(new Status(StatusCode.NotFound, "Person not found"));
            return Task.FromResult(new Empty());
        }
    }
}
