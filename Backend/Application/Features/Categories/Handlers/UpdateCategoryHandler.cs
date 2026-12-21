using Application.Common.Exceptions;
using Application.Features.Categories.Commands;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Categories.Handlers
{
    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, string>
    {
        private readonly ICategoryRepository _categoryRepository;
        public UpdateCategoryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository=categoryRepository;
        }
        public async Task<string> Handle(UpdateCategoryCommand command, CancellationToken ct)
        {
            var category = await _categoryRepository.GetByIdAsync(command.Id, ct);
            if (category == null) throw new ConflictException("No se encontro categoria");
            if (category.Name == command.Name) throw new ConflictException($"La categoria ya tiene el nombre: {category.Name}");

            category.Name = command.Name ?? category.Name;
            category.IconUrl = command.IconUrl ?? category.IconUrl;


            await _categoryRepository.UpdateAsync(category, ct);

            return category.Name;
        }
    }
}
