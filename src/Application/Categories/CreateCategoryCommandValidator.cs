using FluentValidation;

namespace EShop.Application.Categories;


public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{

    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
        .NotEmpty().WithMessage("Kategori adı boş olamaz.")
        .MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(500);
    }
}