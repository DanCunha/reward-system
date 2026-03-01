using Microsoft.AspNetCore.Mvc;
using RewardSystem.Application.DTOs.Reward;
using RewardSystem.Application.Interfaces;

namespace RewardSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RewardsController : ControllerBase
{
    private readonly IRewardService _rewardService;

    public RewardsController(IRewardService rewardService)
    {
        _rewardService = rewardService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRewardRequest request)
    {
        var result = await _rewardService.CreateAsync(request);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _rewardService.GetAllAsync();
        return Ok(result);
    }

    [HttpPost("redeem")]
    public async Task<IActionResult> Redeem([FromBody] RedeemRewardRequest request)
    {
        try
        {
            var result = await _rewardService.RedeemRewardAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
