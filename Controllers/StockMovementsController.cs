using DepositoBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class StockMovementsController : ControllerBase
{
    private readonly DepositoContext _db;

    public StockMovementsController(DepositoContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockMovementResponseDto>>> GetAll()
    {
        var data = await _db.StockMovements
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => new StockMovementResponseDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Type = x.Type,
                Quantity = x.Quantity,
                Reason = x.Reason,
                Notes = x.Notes,
                PreviousStock = x.PreviousStock,
                NewStock = x.NewStock,
                CreatedDate = x.CreatedDate
            })
            .ToListAsync();

        return Ok(data);
    }

    [HttpPost]
    public async Task<ActionResult<StockMovementResponseDto>> Create([FromBody] StockMovementCreateDto dto)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId);
        if (product is null) return BadRequest("Produto não encontrado.");

        var prev = product.CurrentStock;
        var next = dto.Type switch
        {
            "entrada" => prev + dto.Quantity,
            "saida" => prev - dto.Quantity,
            "ajuste" => dto.Quantity,
            _ => prev
        };

        if (dto.Type == "saida" && next < 0)
            return BadRequest("Estoque insuficiente para saída.");

        product.CurrentStock = next;

        var entity = new StockMovement
        {
            ProductId = product.Id,
            ProductName = dto.ProductName,
            Type = dto.Type,
            Quantity = dto.Quantity,
            Reason = dto.Reason,
            Notes = dto.Notes,
            PreviousStock = prev,
            NewStock = next,
            CreatedDate = DateTime.UtcNow
        };

        _db.StockMovements.Add(entity);
        await _db.SaveChangesAsync();

        var response = new StockMovementResponseDto
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            ProductName = entity.ProductName,
            Type = entity.Type,
            Quantity = entity.Quantity,
            Reason = entity.Reason,
            Notes = entity.Notes,
            PreviousStock = entity.PreviousStock,
            NewStock = entity.NewStock,
            CreatedDate = entity.CreatedDate
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StockMovementResponseDto>> GetById(int id)
    {
        var item = await _db.StockMovements
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new StockMovementResponseDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Type = x.Type,
                Quantity = x.Quantity,
                Reason = x.Reason,
                Notes = x.Notes,
                PreviousStock = x.PreviousStock,
                NewStock = x.NewStock,
                CreatedDate = x.CreatedDate
            })
            .FirstOrDefaultAsync();

        if (item is null) return NotFound();
        return Ok(item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] StockMovementUpdateDto dto)
    {
        var entity = await _db.StockMovements.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null) return NotFound();

        entity.ProductId = dto.ProductId;
        entity.ProductName = dto.ProductName;
        entity.Type = dto.Type;
        entity.Quantity = dto.Quantity;
        entity.Reason = dto.Reason;
        entity.Notes = dto.Notes;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.StockMovements.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null) return NotFound();

        _db.StockMovements.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}