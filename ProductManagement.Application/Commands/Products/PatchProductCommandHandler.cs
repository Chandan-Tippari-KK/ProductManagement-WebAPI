using MediatR;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Application.Commands.Products;

public class PatchProductCommandHandler
    : IRequestHandler<PatchProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public PatchProductCommandHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        PatchProductCommand request,
        CancellationToken cancellationToken)
    {
        // Step 1: Find the existing product
        var product = await _repository.GetByIdAsync(request.Id);

        // Step 2: Check whether the product exists
        if (product == null)
        {
            return false;
        }

        // Step 3: Update only the supplied fields
        if (request.Name != null)
        {
            product.Name = request.Name;
        }

        if (request.Description != null)
        {
            product.Description = request.Description;
        }

        if (request.Price.HasValue)
        {
            product.Price = request.Price.Value;
        }

        if (request.StockQuantity.HasValue)
        {
            product.StockQuantity = request.StockQuantity.Value;
        }

        // Step 4: Update modification date
        product.ModifiedDate = DateTime.UtcNow;

        // Step 5: Save changes
        return await _repository.UpdateAsync(product);
    }
}