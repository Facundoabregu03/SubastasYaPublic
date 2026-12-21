using Application.Common.Exceptions;
using Application.DTOs.Category;
using Application.Features.Categories.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Categories.Handlers
{
    public class GetByIdCategoryHandler: IRequestHandler<GetByIdCategoryQuery, CategoryDto?>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        public GetByIdCategoryHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }
        public async Task<CategoryDto?> Handle(GetByIdCategoryQuery query, CancellationToken ct)
        {
            var category = await _categoryRepository.GetByIdAsync(query.Id, ct);

            return category == null ? throw new NotFoundException($"No existe Categoria con Id: {query.Id}"): _mapper.Map<CategoryDto?>(category);
        }
    }
}
