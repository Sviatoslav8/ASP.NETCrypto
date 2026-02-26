using CryptoProj.Domain.Abstractions;
using CryptoProj.Domain.Models;
using CryptoProj.Domain.Models.Requests;
using CryptoProj.Domain.Services.Analytics;
using Microsoft.AspNetCore.Mvc;

namespace CryptoProj.API.Controllers;
[ApiController]
[Route("api/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _service;

    public AnalyticsController(AnalyticsService service)
    {
        _service = service;
    }

    [HttpGet("{cryptocurrencyId:int}")]
    public async Task<IActionResult> Get(int cryptocurrencyId)
    {
        var analytics = await _service.GetByCryptocurrencyId(cryptocurrencyId);

        if (analytics == null)
            return NotFound();

        return Ok(analytics);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AnalyticsRequest request)
    {
        var result = await _service.Add(request);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] AnalyticsRequest request)
    {
        var result = await _service.Update(id, request);
        return Ok(result);
    }
}