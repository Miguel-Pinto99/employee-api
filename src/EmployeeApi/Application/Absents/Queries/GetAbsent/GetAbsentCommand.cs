using MediatR;

namespace EmployeeApi.Application.Absents.Queries.GetAbsent
{
    public class GetAbsentCommand : IRequest<GetAbsentResponse>
    {
        public Guid Id { get; set; }
        public GetAbsentCommand(Guid id)
        {
            Id = id;
        }
    }
}
