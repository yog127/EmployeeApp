using Dapper;
using EmployeeApp.Shared.Commands;
using EmployeeApp.Shared.Models;
using MediatR;
using System.Data;

public class GetEmployeesHandler : IRequestHandler<GetEmployees, List<EmployeeDto>>
{
    private readonly IDbConnection _db;
    public GetEmployeesHandler(IDbConnection db) => _db = db;

    public async Task<List<EmployeeDto>> Handle(GetEmployees request, CancellationToken cancellationToken)
    {
        var sql = "SELECT Id, Name, Position FROM Employees";
        var employees = await _db.QueryAsync<EmployeeDto>(sql);
        return employees.ToList();
    }
}
