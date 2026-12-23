using employee_api.Models;
using employee_api.Persistence;

namespace employee_api.Tests.Persistence.ApplicationUserRepositoryTests
{
    public class ApplicationUserRepositoryTestsBase : RepositoryTestsBase
    {
        protected readonly ApplicationUserRepository repository;

        public ApplicationUserRepositoryTestsBase()
        {
            repository = new ApplicationUserRepository(context);
            SetupDb(repository);
        }

        public async void SetupDb(ApplicationUserRepository repository)
        {
            var applicationUser = new ApplicationUser
            {
                Id = 1,
                FirstName = "Test User",
                CheckedIn = true,
                OfficeLocation = "1",
                WorkPatterns = new List<WorkPattern>()
            };

            var userInDb = await repository.CreateApplicationUserAsync(applicationUser, CancellationToken.None);

        }

    }
}
