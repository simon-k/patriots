using FluentValidation;
using PatriotsSocial.Api.Models.Reply;

namespace PatriotsSocial.Api.Validators;

public class EditReplyRequestValidator : AbstractValidator<EditReplyRequest>
{
    public EditReplyRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required")
            .Length(1, 2000)
            .WithMessage("Content must be between 1 and 2000 characters");
    }
}
