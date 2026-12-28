using MediatR;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Application.Commands.Products;

public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        // Delete product using repository
        var result = await _repository.DeleteAsync(request.Id);

        return result;
    }
}