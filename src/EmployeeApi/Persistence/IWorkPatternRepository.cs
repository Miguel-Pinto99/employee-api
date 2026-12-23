using EmployeeApi.Data;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Persistence
{
    public interface IWorkPatternRepository
    {
        public Task<WorkPattern> CreateWorkPatternAsync(WorkPattern workPattern, CancellationToken cancellationToken);
        public Task<WorkPattern> UpdateWorkPatternAsync(WorkPattern workPattern, CancellationToken cancellationToken);
        public Task<WorkPattern> DeleteWorkPatternAsync(Guid id, CancellationToken cancellationToken);
        public Task<WorkPattern> GetWorkPatternAsync(Guid id, CancellationToken cancellationToken);
        public Task<List<WorkPattern>> GetAllWorkPatternsAsync(CancellationToken cancellationToken);


    }
}
