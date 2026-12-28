using MediatR;
using ProductManagement.Application.DTOs.Authentication;

namespace ProductManagement.Application.Commands.Authentication;

public class RegisterUserCommand : IRequest<AuthResponseDto>
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
