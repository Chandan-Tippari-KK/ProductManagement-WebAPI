
using MediatR;
using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Queries;

public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public int Id { get; set; }

    public GetProductByIdQuery(int id)
    {
        Id = id;
    }
}
