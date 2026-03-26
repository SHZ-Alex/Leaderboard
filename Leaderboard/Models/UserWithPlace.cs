namespace Leaderboard.Models;

public class UserWithPlace(long userId, int place)
{
    public long UserId { get; } = userId;
    public int Place { get; } = place;
}
