using Microsoft.AspNetCore.Mvc;
using VoucherApi.Models;
using VoucherApi.Services;

namespace VoucherApi.Controllers;

[ApiController]
[Route("api/employee")]
public class EmployeeController : ControllerBase
{
    private readonly EmployeeDataService _employeeDataService;

    public EmployeeController(EmployeeDataService employeeDataService)
    {
        _employeeDataService = employeeDataService;
    }

    [HttpGet("{id}/balance")]
    public ActionResult<EmployeeBalance> GetBalance(string id)
    {
        var balance = _employeeDataService.GetEmployeeBalance(id);

        if (balance == null)
        {
            return NotFound(new { message = "Employee not found" });
        }

        return Ok(balance);
    }

    [HttpGet("{id}/transactions")]
    public ActionResult<List<Transaction>> GetTransactions(string id)
    {
        var balance = _employeeDataService.GetEmployeeBalance(id);

        if (balance == null)
        {
            return NotFound(new { message = "Employee not found" });
        }

        var transactions = _employeeDataService.GetEmployeeTransactions(id);
        return Ok(transactions);
    }
}
