using EmployeeLeaveManagementApi.DTOs;
using EmployeeLeaveManagementApi.Interface;

using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeesController(
        IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEmployees()
    {
        var employees =
            await _employeeRepository.GetAllEmployees();

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        var employee =
            await _employeeRepository.GetEmployeeById(id);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee(
        CreateEmployeeRequestDto dto)
    {
        var employee =
            await _employeeRepository.CreateEmployee(dto);

        return CreatedAtAction(
            nameof(GetEmployeeById),
            new { id = employee.Id },
            employee);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(
        int id,
        UpdateEmployeeRequestDto dto)
    {
        var employee =
            await _employeeRepository.UpdateEmployee(id, dto);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var deleted =
            await _employeeRepository.DeleteEmployee(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpGet("leaves/{id}")]
    public async Task<IActionResult>
        GetEmployeeLeaveHistory(int id)
    {
        var leaves =
            await _employeeRepository
                .GetEmployeeLeaveHistory(id);

        return Ok(leaves);
    }

    [HttpGet("on-leave")]
    public async Task<IActionResult>
        GetEmployeesOnLeave()
    {
        var employees =
            await _employeeRepository
                .GetEmployeesOnLeave();

        return Ok(employees);
    }
}