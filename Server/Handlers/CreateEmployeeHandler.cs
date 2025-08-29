using Dapper;
using EmployeeApp.Shared.Commands;
using EmployeeApp.Shared.Models;
using MediatR;
using System.Data;

namespace EmployeeApp.Server.Handlers;

public class CreateEmployeeHandler : IRequestHandler<CreateEmployee, EmployeeDto>
{
    private readonly IDbConnection _db;
    public CreateEmployeeHandler(IDbConnection db) => _db = db;

    public async Task<EmployeeDto> Handle(CreateEmployee request, CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT INTO Employees (Name, Position)
            OUTPUT INSERTED.Id, INSERTED.Name, INSERTED.Position
            VALUES (@Name, @Position);";

        return await _db.QuerySingleAsync<EmployeeDto>(sql, new { request.Name, request.Position });
    }
}
