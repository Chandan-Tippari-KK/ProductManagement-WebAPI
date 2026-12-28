
using MediatR;
using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Commands.Products;

public class UpsertProductCommand : IRequest<UpsertProductResultDto>
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }
}
