using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class PersonMutation
    {
        public async Task<Person> AddPerson(
            PersonInput input,
            [Service] StoreDbContext dbContext)
        {
            var person = new Person
            {
                FirstName = input.FirstName,
                LastName = input.LastName,
                DateOfBirth = input.DateOfBirth
            };

            dbContext.People.Add(person);
            await dbContext.SaveChangesAsync();
            return person;
        }

        public async Task<Person> UpdatePerson(
            int id,
            PersonInput input,
            [Service] StoreDbContext dbContext)
        {
            var person = await FindPersonOrThrowAsync(id, dbContext);

            person.FirstName = input.FirstName;
            person.LastName = input.LastName;
            person.DateOfBirth = input.DateOfBirth;

            await dbContext.SaveChangesAsync();
            return person;
        }

        public async Task<bool> DeletePerson(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var person = await FindPersonOrThrowAsync(id, dbContext);

            dbContext.People.Remove(person);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<Person> FindPersonOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var person = await dbContext.People.FindAsync(id);
            if (person == null)
                throw new GraphQLException($"Person with id {id} not found.");
            return person;
        }
    }
}