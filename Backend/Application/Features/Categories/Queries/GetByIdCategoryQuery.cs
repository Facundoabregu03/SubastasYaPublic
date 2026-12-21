using Application.DTOs.Category;
using MediatR;


namespace Application.Features.Categories.Queries
{
    public record GetByIdCategoryQuery(int Id):IRequest<CategoryDto?>;
}
