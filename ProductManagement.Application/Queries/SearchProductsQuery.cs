using MediatR;
using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Queries;

public class SearchProductsQuery : IRequest<PagedResultDto<ProductDto>>
{
    public string? Search { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
