using FluentValidation;
using ArtGalleryApi.Controllers;

namespace ArtGalleryApi.Validators
{
    public class CreateArtworkValidator : AbstractValidator<CreateArtworkRequest>
    {
        public CreateArtworkValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(1000);
            RuleFor(x => x.Style).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PaintType).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ColorTheme).MaximumLength(100).When(x => !string.IsNullOrEmpty(x.ColorTheme));
            RuleFor(x => x.Region).MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Region));
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.ImagePath).NotEmpty();
            RuleFor(x => x.CategoryId).GreaterThan(0).When(x => x.CategoryId.HasValue);
        }
    }
}
