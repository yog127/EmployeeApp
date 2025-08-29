using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Shared.Commands
{

    public record DeleteEmployee(int Id) : IRequest<bool>;
}
