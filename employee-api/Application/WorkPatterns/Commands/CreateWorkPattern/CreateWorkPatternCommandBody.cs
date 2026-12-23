using employee_api.Models;
using MediatR;

namespace employee_api.Application.WorkPatterns.Commands.CreateWorkPattern
{
    public class CreateWorkPatternCommandBody
    {
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<WorkPatternPart>? Parts { get; set; }
    }
}
