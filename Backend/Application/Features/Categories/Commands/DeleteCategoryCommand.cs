using MediatR;


namespace Application.Features.Categories.Commands
{
    public record DeleteCategoryCommand(int Id): IRequest<string>;
}
