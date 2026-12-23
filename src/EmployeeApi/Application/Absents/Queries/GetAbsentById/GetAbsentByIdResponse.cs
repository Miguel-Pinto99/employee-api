using EmployeeApi.Models;

namespace EmployeeApi.Application.Absents.Queries.GetAbsentById
{
    public class GetAbsentByIdResponse
    {
        public List<Models.Absent>? ListAbsent { get; set; }
    }
}
