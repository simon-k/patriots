namespace PatriotsSocial.Core.Entities;

/// <summary>
/// Value object representing reaction counts for posts and replies
/// </summary>
public class ReactionCounts
{
    public int Like { get; set; }
    public int Love { get; set; }
    public int Celebrate { get; set; }
    public int Insightful { get; set; }

    public ReactionCounts()
    {
        Like = 0;
        Love = 0;
        Celebrate = 0;
        Insightful = 0;
    }

    public int Total => Like + Love + Celebrate + Insightful;
}
