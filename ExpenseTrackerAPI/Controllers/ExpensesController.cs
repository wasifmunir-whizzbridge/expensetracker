using ExpenseTrackerAPI.DTOs.Expense;
using ExpenseTrackerAPI.Helpers;
using ExpenseTrackerAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Controllers;

[ApiController]
[Route("api/expenses")]
[Authorize]
[Produces("application/json")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
        => _expenseService = expenseService;

    /// <summary>Get all expenses for the authenticated user.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ExpenseResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var userId = JwtHelper.GetUserIdFromClaims(User);
        var result = await _expenseService.GetAllAsync(userId);
        return Ok(result);
    }

    /// <summary>Get a single expense by ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ExpenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = JwtHelper.GetUserIdFromClaims(User);
        var result = await _expenseService.GetByIdAsync(id, userId);
        return Ok(result);
    }

    /// <summary>Get an expense summary with optional date range filter.</summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ExpenseSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var userId = JwtHelper.GetUserIdFromClaims(User);
        var result = await _expenseService.GetSummaryAsync(userId, from, to);
        return Ok(result);
    }

    /// <summary>Create a new expense record.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ExpenseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateExpenseRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userId = JwtHelper.GetUserIdFromClaims(User);
        var result = await _expenseService.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Update an existing expense record.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ExpenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExpenseRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userId = JwtHelper.GetUserIdFromClaims(User);
        var result = await _expenseService.UpdateAsync(id, request, userId);
        return Ok(result);
    }

    /// <summary>Delete an expense record.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = JwtHelper.GetUserIdFromClaims(User);
        await _expenseService.DeleteAsync(id, userId);
        return NoContent();
    }
}
