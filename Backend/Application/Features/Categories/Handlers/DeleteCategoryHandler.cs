using Application.Common.Exceptions;
using Application.Features.Categories.Commands;
using Application.Interfaces;
using MediatR;


namespace Application.Features.Categories.Handlers
{
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, string>
    {
        private readonly ICategoryRepository _categoryRepository;
        public DeleteCategoryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository=categoryRepository;
        }
        public async Task<string> Handle(DeleteCategoryCommand command, CancellationToken ct) 
        {
            var category = await _categoryRepository.GetByIdAsync(command.Id, ct);
            if (category==null) throw new NotFoundException($"Categoria con Id :{command.Id}, no fue encontrada");

            await _categoryRepository.DeleteAsync(command.Id, ct);
            return category.Name;
        }
    }
}
