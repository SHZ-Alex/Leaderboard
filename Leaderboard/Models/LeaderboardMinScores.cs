namespace Leaderboard.Models;

public class LeaderboardMinScores(int firstPlaceMinScore, int secondPlaceMinScore, int thirdPlaceMinScore)
{
    public int FirstPlaceMinScore { get; } = firstPlaceMinScore;
    public int SecondPlaceMinScore { get; } = secondPlaceMinScore;
    public int ThirdPlaceMinScore { get; } = thirdPlaceMinScore;
}
