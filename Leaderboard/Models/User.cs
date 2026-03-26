namespace Leaderboard.Models;

public class User(long userId, int score) : IUserWithScore
{
    public long UserId { get; } = userId;
    public int Score { get; } = score;
}
