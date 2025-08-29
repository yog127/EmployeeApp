using Dapper;
using EmployeeApp.Shared.Commands;
using MediatR;
using System.Data;

namespace EmployeeApp.Server.Handlers;

public class DeleteEmployeeHandler : IRequestHandler<DeleteEmployee, bool>
{
    private readonly IDbConnection _db;

    public DeleteEmployeeHandler(IDbConnection db)
    {
        _db = db;
    }

    public async Task<bool> Handle(DeleteEmployee request, CancellationToken cancellationToken)
    {
        var sql = "DELETE FROM Employees WHERE Id = @Id";
        var rows = await _db.ExecuteAsync(sql, new { request.Id });
        return rows > 0;
    }
}
