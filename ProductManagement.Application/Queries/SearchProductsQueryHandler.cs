using MediatR;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;

namespace ProductManagement.Application.Queries;

public class SearchProductsQueryHandler
    : IRequestHandler<SearchProductsQuery, PagedResultDto<ProductDto>>
{
    private readonly IProductRepository _repository;

    public SearchProductsQueryHandler(
        IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResultDto<ProductDto>> Handle(
        SearchProductsQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.SearchAsync(request);
    }
}