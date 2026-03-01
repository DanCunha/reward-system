using Microsoft.AspNetCore.Mvc;
using RewardSystem.Application.DTOs.Child;
using RewardSystem.Application.Interfaces;

namespace RewardSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChildrenController : ControllerBase
{
    private readonly IChildService _childService;

    public ChildrenController(IChildService childService)
    {
        _childService = childService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateChildRequest request)
    {
        var result = await _childService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _childService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _childService.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }
}
