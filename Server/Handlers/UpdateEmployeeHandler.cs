using Dapper;
using EmployeeApp.Shared.Commands;
using EmployeeApp.Shared.Models;
using MediatR;
using System.Data;

namespace EmployeeApp.Server.Handlers;

public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployee, EmployeeDto?>
{
    private readonly IDbConnection _db;
    public UpdateEmployeeHandler(IDbConnection db) => _db = db;

    public async Task<EmployeeDto?> Handle(UpdateEmployee request, CancellationToken cancellationToken)
    {
        const string sql = @"
        UPDATE Employees
        SET Name = @Name, Position = @Position
        WHERE Id = @Id;

        SELECT Id, Name, Position FROM Employees WHERE Id = @Id;";

        return await _db.QuerySingleOrDefaultAsync<EmployeeDto>(sql, request);
    }
}
