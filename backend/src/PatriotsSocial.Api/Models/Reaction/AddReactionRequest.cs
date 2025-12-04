using PatriotsSocial.Core.Entities;

namespace PatriotsSocial.Api.Models.Reaction;

public class AddReactionRequest
{
    public required ReactionType ReactionType { get; set; }
}
