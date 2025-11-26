using FluentValidation;
using PatriotsSocial.Api.Models.Reply;

namespace PatriotsSocial.Api.Validators;

public class CreateReplyRequestValidator : AbstractValidator<CreateReplyRequest>
{
    public CreateReplyRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required")
            .Length(1, 2000)
            .WithMessage("Content must be between 1 and 2000 characters");
    }
}
