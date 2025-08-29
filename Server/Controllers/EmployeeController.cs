using EmployeeApp.Shared;
using EmployeeApp.Shared.Commands;
using EmployeeApp.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public Task<List<EmployeeDto>> GetEmployees() =>
        _mediator.Send(new GetEmployees());

    [HttpGet("{id:int}")]
    public Task<EmployeeDto?> GetEmployee(int id) =>
        _mediator.Send(new GetEmployeeById(id));

    [HttpPost]
    public Task<EmployeeDto> CreateEmployee([FromBody] CreateEmployee command) =>
        _mediator.Send(command);

    [HttpPut("{id:int}")]
    public Task<EmployeeDto?> UpdateEmployee(int id, [FromBody] UpdateEmployee command) =>
        _mediator.Send(new UpdateEmployee
        {
            Id = id,
            Name = command.Name,
            Position = command.Position
        });


    [HttpDelete("{id:int}")]
    public Task<bool> DeleteEmployee(int id) =>
        _mediator.Send(new DeleteEmployee(id));
}
