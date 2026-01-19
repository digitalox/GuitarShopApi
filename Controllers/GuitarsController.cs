using GuitarShopApi.Dtos;
using GuitarShopApi.Models;
using GuitarShopApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GuitarShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuitarsController : ControllerBase
{
    private readonly IGuitarRepository _repo;

    public GuitarsController(IGuitarRepository repo) => _repo = repo;

    // GET /api/guitars?brand=Fender&type=Electric
    [HttpGet]
    public ActionResult<IEnumerable<Guitar>> GetAll([FromQuery] string? brand, [FromQuery] string? type)
    {
        var guitars = _repo.GetAll(brand, type);
        return Ok(guitars);
    }

    // GET /api/guitars/{id}
    [HttpGet("{id:guid}")]
    public ActionResult<Guitar> GetById(Guid id)
    {
        var guitar = _repo.GetById(id);
        return guitar is null ? NotFound() : Ok(guitar);
    }

    // POST /api/guitars
    [HttpPost]
    public ActionResult<Guitar> Create([FromBody] CreateGuitarDto dto)
    {
        var guitar = new Guitar
        {
            Brand = dto.Brand,
            Model = dto.Model,
            Type = dto.Type,
            Year = dto.Year,
            Price = dto.Price,
            SerialNumber = dto.SerialNumber
        };

        _repo.Add(guitar);

        // Returns 201 + Location header pointing to GET by id
        return CreatedAtAction(nameof(GetById), new { id = guitar.Id }, guitar);
    }

    // PUT /api/guitars/{id}
    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] UpdateGuitarDto dto)
    {
        var existing = _repo.GetById(id);
        if (existing is null) return NotFound();

        existing.Brand = dto.Brand;
        existing.Model = dto.Model;
        existing.Type = dto.Type;
        existing.Year = dto.Year;
        existing.Price = dto.Price;
        existing.SerialNumber = dto.SerialNumber;

        _repo.Update(existing);
        return NoContent(); // 204
    }

    // DELETE /api/guitars/{id}
    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var removed = _repo.Delete(id);
        return removed ? NoContent() : NotFound();
    }
}
