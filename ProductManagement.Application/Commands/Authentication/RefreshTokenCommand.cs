using MediatR;
using ProductManagement.Application.DTOs.Authentication;

namespace ProductManagement.Application.Commands.Authentication;

public class RefreshTokenCommand : IRequest<AuthResponseDto>
{
    public string RefreshToken { get; set; } = string.Empty;
}
