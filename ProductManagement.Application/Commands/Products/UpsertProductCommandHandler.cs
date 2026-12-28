
using MediatR;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Commands.Products;

public class UpsertProductCommandHandler
    : IRequestHandler<UpsertProductCommand, UpsertProductResultDto>
{
    private readonly IProductRepository _repository;

    public UpsertProductCommandHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<UpsertProductResultDto> Handle(
        UpsertProductCommand request,
        CancellationToken cancellationToken)
    {
        // Step 1: Check whether the product already exists.
        var existingProduct =
            await _repository.GetByIdAsync(request.Id);

        // Step 2: Update the existing product.
        if (existingProduct != null)
        {
            existingProduct.Name = request.Name;
            existingProduct.Description = request.Description;
            existingProduct.Price = request.Price;
            existingProduct.StockQuantity = request.StockQuantity;
            existingProduct.ModifiedDate = DateTime.UtcNow;

            var isUpdated =
                await _repository.UpdateAsync(existingProduct);

            if (!isUpdated)
            {
                throw new InvalidOperationException(
                    "Unable to update the product.");
            }

            return new UpsertProductResultDto
            {
                Id = existingProduct.Id,
                IsCreated = false
            };
        }

        // Step 3: Create a new product.
        var newProduct = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        // Step 4: Save the new product.
        var createdProduct =
            await _repository.CreateAsync(newProduct);

        // Step 5: Return the creation result.
        return new UpsertProductResultDto
        {
            Id = createdProduct.Id,
            IsCreated = true
        };
    }
}
