using EmployeeApp.Shared.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Shared.Commands
{
    public class UpdateEmployee : IRequest<EmployeeDto?>
    {
        public int Id { get; set; }


        public string Name { get; set; } = string.Empty;


        public string Position { get; set; } = string.Empty;
    }

}
