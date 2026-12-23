using System;
using employee_api.Models;
using MediatR;

namespace employee_api.Application.ApplicationUsers.Queries.EditWorkPatterm
{
    public class EditAbsentCommandBody
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string? Description { get; set; }
    }
}
