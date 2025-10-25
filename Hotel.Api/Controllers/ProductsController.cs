using Hotel.Core.DTOs;
using Hotel.Core.Entities;
using Hotel.Core.Interfaces;
using Hotel.Core.Mapping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IGenericRepository<Product> _repo;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IGenericRepository<Product> repo, ILogger<ProductsController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var items = await _repo.ListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var item = await _repo.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] ProductDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var entity = dto.ToEntity();
        await _repo.AddAsync(entity);
        if (await _repo.SaveChangesAsync())
        {
            _logger.LogInformation("Product created: {@Product}", entity);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }
        return BadRequest("Could not save");
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return NotFound();

        dto.MapTo(entity);
        await _repo.UpdateAsync(entity);
        return await _repo.SaveChangesAsync() ? NoContent() : BadRequest("Could not save");
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return NotFound();

        await _repo.DeleteAsync(entity);
        return await _repo.SaveChangesAsync() ? NoContent() : BadRequest("Could not delete");
    }
}
