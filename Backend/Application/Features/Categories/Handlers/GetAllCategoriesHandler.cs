using Application.DTOs.Category;
using Application.Features.Categories.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Categories.Handlers
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto?>>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;
        public GetAllCategoriesHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
        }
        public async Task<List<CategoryDto?>> Handle(GetAllCategoriesQuery query, CancellationToken ct)
        {
            var categories = await _categoryRepository.GetAllAsync(ct);
            return _mapper.Map<List<CategoryDto?>>(categories);
        }
    }
}
    