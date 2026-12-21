using MediatR;


namespace Application.Features.Categories.Commands
{
    public record UpdateCategoryCommand(int Id, string? Name, string? IconUrl):IRequest<string>;
}
