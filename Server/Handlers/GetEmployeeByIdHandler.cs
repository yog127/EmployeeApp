using Dapper;
using EmployeeApp.Shared.Commands;
using EmployeeApp.Shared.Models;
using MediatR;
using System.Data;

namespace EmployeeApp.Server.Handlers;

public class GetEmployeeByIdHandler : IRequestHandler<GetEmployeeById, EmployeeDto?>
{
    private readonly IDbConnection _db;
    public GetEmployeeByIdHandler(IDbConnection db) => _db = db;

    public async Task<EmployeeDto?> Handle(GetEmployeeById request, CancellationToken cancellationToken)
    {
        const string sql = "SELECT Id, Name, Position FROM Employees WHERE Id = @Id;";
        return await _db.QuerySingleOrDefaultAsync<EmployeeDto>(sql, new { request.Id });
    }
}
