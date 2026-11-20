using Application.DTOs.AssetClasses;
using Application.Features.AssetClasses;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.AssetClasses;

[ApiController]
[Route("api/asset-classes")]
public sealed class AssetClassController : ControllerBase
{
    private readonly IAssetClassService _service;

    public AssetClassController(IAssetClassService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AssetClassResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await _service.GetAllAsync(cancellationToken));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAssetClassRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, UpdateAssetClassRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : NotFound(result.Error);
    }
}
