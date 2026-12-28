using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.Commands.Products;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Queries;
using ProductManagement.Domain.Constants;

namespace ProductManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/Products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _mediator.Send(
            new GetAllProductsQuery());

        return Ok(products);
    }

    // GET: api/Products/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var query = new GetProductByIdQuery(id);

        var product = await _mediator.Send(query);

        if (product == null)
            return NotFound();

        return Ok(product);
    }


    // POST: api/Products
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateProductDto dto)
    {
        var command = new CreateProductCommand
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity
        };

        var productId = await _mediator.Send(command);

        return CreatedAtAction(
            nameof(GetById),
            new { id = productId },
            new { id = productId });
    }


    // PUT: api/Products/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateProductDto dto)
    {
        var command = new UpdateProductCommand
        {
            Id = id,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity
        };

        var result = await _mediator.Send(command);

        if (!result)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/Products/5
    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var command = new DeleteProductCommand(id);

        var result = await _mediator.Send(command);

        if (!result)
            return NotFound();

        return NoContent();
    }


    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] SearchProductsQuery query)
    {
        // Validate pagination
        if (query.PageNumber < 1)
            return BadRequest("Page number must be at least 1.");

        if (query.PageSize < 1 || query.PageSize > 100)
            return BadRequest("Page size must be between 1 and 100.");

        // Validate price range
        if (query.MinPrice.HasValue &&
            query.MaxPrice.HasValue &&
            query.MinPrice > query.MaxPrice)
        {
            return BadRequest(
                "Minimum price cannot be greater than maximum price.");
        }

        // Validate sorting field
        var allowedSortFields = new[]
        {
        "name",
        "price",
        "stockquantity"
    };

        if (!string.IsNullOrWhiteSpace(query.SortBy) &&
            !allowedSortFields.Contains(query.SortBy,
                StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(
                "Invalid sort field. Use name, price, or stockquantity.");
        }

        var result = await _mediator.Send(query);

        return Ok(result);
    }


    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(
        int id,
        [FromBody] PatchProductDto dto)
    {
        var command = new PatchProductCommand
        {
            Id = id,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity
        };

        var result = await _mediator.Send(command);

        if (!result)
        {
            return NotFound(new
            {
                message = $"Product with ID {id} was not found."
            });
        }

        return NoContent();
    }


    [HttpPut("upsert/{id}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Upsert(
        int id,
        [FromBody] UpsertProductDto dto)
    {
        var command = new UpsertProductCommand
        {
            Id = id,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity
        };

        var result = await _mediator.Send(command);

        if (result.IsCreated)
        {
            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                new
                {
                    message = "Product created successfully.",
                    id = result.Id
                });
        }

        return Ok(new
        {
            message = "Product updated successfully.",
            id = result.Id
        });
    }
}
