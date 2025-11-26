using FluentValidation;
using PatriotsSocial.Api.Models.Reaction;
using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Api.Validators;

public class AddReactionRequestValidator : AbstractValidator<AddReactionRequest>
{
    public AddReactionRequestValidator()
    {
        RuleFor(x => x.ReactionType)
            .IsInEnum()
            .WithMessage("ReactionType must be a valid value: Like, Love, Celebrate, or Insightful");
    }
}
