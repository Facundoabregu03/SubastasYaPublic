using Application.DTOs.Category;
using MediatR;


namespace Application.Features.Categories.Queries
{
    public record GetAllCategoriesQuery():IRequest<List<CategoryDto?>>;
    
}
