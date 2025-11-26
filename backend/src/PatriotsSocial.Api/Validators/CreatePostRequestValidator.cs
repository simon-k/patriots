using FluentValidation;
using PatriotsSocial.Api.Models.Post;

namespace PatriotsSocial.Api.Validators;

public class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Post content is required")
            .Length(1, 5000).WithMessage("Post content must be between 1 and 5000 characters");
    }
}
