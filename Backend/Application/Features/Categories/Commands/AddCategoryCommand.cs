using MediatR;

namespace Application.Features.Categories.Commands
{
    public record AddCategoryCommand(string Name, string IconUrl): IRequest<string>;
}
