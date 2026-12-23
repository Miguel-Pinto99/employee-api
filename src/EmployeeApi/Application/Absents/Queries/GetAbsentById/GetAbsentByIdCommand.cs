using MediatR;

namespace EmployeeApi.Application.Absents.Queries.GetAbsentById
{
    public class GetAbsentByIdCommand : IRequest<GetAbsentByIdResponse>
    {
        public int UserId { get; set; }

        public GetAbsentByIdCommand(int userId)
        {
            UserId = userId;
        }
    }
}
