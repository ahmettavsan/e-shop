
using EShop.Application.Abstractions;
using EShop.Domain.Entities;
using FluentValidation;

namespace EShop.Application.Categories;

public class CreateCategoryCommandHandler
{
    private readonly ICategoryRepository _categoryReposityory;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateCategoryCommand> _validator;

    public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork,
          IValidator<CreateCategoryCommand> validator)
    {
        _categoryReposityory = categoryRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<int> Handle(CreateCategoryCommand command, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(command, ct);
        var category = new Category
        {
            Name = command.Name,
            Description = command.Description
        };
        await _categoryReposityory.AddAsync(category, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        // SaveChanges sonrası EF, DB'nin ürettiği Id'yi entity'ye geri yazar;
        return category.Id;
    }

}