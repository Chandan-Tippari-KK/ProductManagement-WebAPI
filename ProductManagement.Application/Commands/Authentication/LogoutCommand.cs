using MediatR;

namespace ProductManagement.Application.Commands.Authentication;

public class LogoutCommand : IRequest<bool>
{
    public string RefreshToken { get; set; } = string.Empty;
}
