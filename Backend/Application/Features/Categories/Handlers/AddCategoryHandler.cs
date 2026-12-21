using Application.Common.Exceptions;
using Application.Features.Categories.Commands;
using Application.Interfaces;
using MediatR;
using Domain.Entities;


namespace Application.Features.Categories.Handlers
{
    public class AddCategoryHandler : IRequestHandler<AddCategoryCommand, string>
    {
        private readonly ICategoryRepository _categoryRepository;
        public AddCategoryHandler(ICategoryRepository categoryRepository )
        {
            _categoryRepository=categoryRepository;
        }
        public async Task<string> Handle(AddCategoryCommand command, CancellationToken ct)
        {
            var result = await _categoryRepository.GetByNameAsync(command.Name, ct);
            if (result != null) throw new ConflictException("Ya existe una categoria con ese nombre");

            var category = new Category
            {
                Name= command.Name,
                IconUrl= command.IconUrl
            };
            await _categoryRepository.AddAsync(category,ct);

            return category.Name;
        }
    }
}
