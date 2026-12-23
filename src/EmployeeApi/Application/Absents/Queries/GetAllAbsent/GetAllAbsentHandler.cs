using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EmployeeApi.Data;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Application.Absents.Queries.GetAllAbsent
{
    public class GetAllAbsentHandler : IRequestHandler<GetAllAbsentCommand, GetAllAbsentResponse>
    {
        private readonly IAbsentRepository _repository;

        public GetAllAbsentHandler(IAbsentRepository repository)
        {
            _repository = repository;

        }

        public async Task<GetAllAbsentResponse> Handle(GetAllAbsentCommand command, CancellationToken cancellationToken)
        {
            if (command is null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            var gotAbsent = await _repository.GetAllAbsentAsync(cancellationToken);

            return new GetAllAbsentResponse
            {
                ListAbsent = gotAbsent
            };
        }
    }
}
