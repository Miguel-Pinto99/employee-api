using System;
using EmployeeApi.Models;
using MediatR;

namespace EmployeeApi.Application.Absents.Commands.EditAbsent
{
    public class EditAbsentCommandBody
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string? Description { get; set; }
    }
}
