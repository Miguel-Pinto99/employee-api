using employee_api.Data;
using employee_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MQTTnet.Client;
using MQTTnet;
using Newtonsoft.Json;
using System.Linq.Expressions;

namespace employee_api.Persistence
{
    public class WorkPatternRepository : IWorkPatternRepository
    {
        private readonly AppDbContext _context;
        public WorkPatternRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<WorkPattern> CreateWorkPatternAsync(WorkPattern workPattern, CancellationToken cancellationToken)
        {
            if (workPattern is null)
            {
                throw new ArgumentNullException(nameof(workPattern));
            }

            try
            {
                workPattern.Id = Guid.NewGuid();

                foreach (var workPatternPart in workPattern.Parts)
                    workPatternPart.Id = Guid.NewGuid();

                await _context.WorkPattern.AddAsync(workPattern, cancellationToken);
                await _context.SaveChangesAsync();

            }
            catch (Exception exception) when (exception is DbUpdateException or InvalidOperationException)
            {
                workPattern = null;
            }
            return workPattern;
        }
        public async Task<WorkPattern> UpdateWorkPatternAsync(WorkPattern workPattern, CancellationToken cancellationToken)
        {
            if (workPattern is null)
            {
                throw new ArgumentNullException(nameof(workPattern));
            }

            var result = await _context.WorkPattern.Include(x => x.Parts).FirstOrDefaultAsync(x => x.Id == workPattern.Id, cancellationToken);
            if (result != null)
            {
                result.StartDate = workPattern.StartDate;
                result.EndDate = workPattern.EndDate;
                if (workPattern.Parts != null)
                {
                    // The parts are replaced as a whole, so the new ones never reuse a tracked key.
                    foreach (var part in workPattern.Parts)
                        part.Id = Guid.Empty;

                    if (result.Parts != null)
                        _context.RemoveRange(result.Parts);
                }
                result.Parts = workPattern.Parts;
                await _context.SaveChangesAsync(cancellationToken);
            }
            return result;
        }
        public async Task<WorkPattern> GetWorkPatternAsync(Guid id, CancellationToken cancellationToken)
        {

            var result = await _context.WorkPattern.Include(x => x.Parts).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return result;

        }
        public async Task<List<WorkPattern>> GetAllWorkPatternsAsync(CancellationToken cancellationToken)
        {

            var result = await _context.WorkPattern.Include(x => x.Parts).ToListAsync(cancellationToken);
            return result;

        }
        public async Task<WorkPattern> DeleteWorkPatternAsync(Guid id, CancellationToken cancellationToken)
        {         
            var result = await _context.WorkPattern.Include(x => x.Parts).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (result != null)
            {
                _context.WorkPattern.Remove(result);
                await _context.SaveChangesAsync(cancellationToken);
            }
            return result;
        }
    }

}



