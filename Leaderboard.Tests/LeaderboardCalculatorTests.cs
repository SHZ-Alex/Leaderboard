using Leaderboard.Models;
using Leaderboard.Services;

namespace Leaderboard.Tests;

public class LeaderboardCalculatorTests
{
    private readonly ILeaderboardCalculator _leaderboardCalculator = new LeaderboardCalculator();
    private static readonly LeaderboardMinScores _minScores = new(100, 50, 10);

    #region Default Tests

    // 4 5 6
    [Fact]
    public void NotEnoughScoreForFirstPlaces()
    {
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 3),
            new(userId: 2, score: 2),
            new(userId: 3, score: 1)
        };

        var result = _leaderboardCalculator.CalculatePlaces(usersWithScores, _minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 4),
            new(userId: 2, place: 5),
            new(userId: 3, place: 6)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 1 4 5 6
    [Fact]
    public void OnlyFirstPlaceAndLowScores()
    {
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 100),
            new(userId: 2, score: 3),
            new(userId: 3, score: 2),
            new(userId: 4, score: 1)
        };

        var result = _leaderboardCalculator.CalculatePlaces(usersWithScores, _minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 1),
            new(userId: 2, place: 4),
            new(userId: 3, place: 5),
            new(userId: 4, place: 6)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 1
    [Fact]
    public void OnlyFirstPlace()
    {
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 111)
        };

        var result = _leaderboardCalculator.CalculatePlaces(usersWithScores, _minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 1)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 2
    [Fact]
    public void OnlySecondPlace()
    {
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 55)
        };

        var result = _leaderboardCalculator.CalculatePlaces(usersWithScores, _minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 2)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    // 3
    [Fact]
    public void OnlyThirdlace()
    {
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 15)
        };

        var result = _leaderboardCalculator.CalculatePlaces(usersWithScores, _minScores);

        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 3)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    #endregion
    
    #region New tests
    
    [Fact]
    public void GapInPrizePlaces()
    {
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 120),
            new(userId: 2, score: 15),
            new(userId: 3, score: 5)
        };

        var result = _leaderboardCalculator.CalculatePlaces(usersWithScores, _minScores);
        
        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 1),
            new(userId: 2, place: 3),
            new(userId: 3, place: 4)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    [Fact]
    public void FullLeaderboard()
    {
        var usersWithScores = new List<User>
        {
            new(userId: 1, score: 150),
            new(userId: 2, score: 120),
            new(userId: 3, score: 80),
            new(userId: 4, score: 60),
            new(userId: 5, score: 20),
            new(userId: 6, score: 5)
        };

        var result = _leaderboardCalculator.CalculatePlaces(usersWithScores, _minScores);
        
        var expectedResult = new List<UserWithPlace>
        {
            new(userId: 1, place: 1),
            new(userId: 2, place: 2),
            new(userId: 3, place: 3),
            new(userId: 4, place: 4),
            new(userId: 5, place: 5),
            new(userId: 6, place: 6)
        };

        Assert.True(CheckResult(result, expectedResult));
    }

    #endregion

    #region Helper Methods

    private static bool CheckResult(IReadOnlyList<UserWithPlace>? result, IReadOnlyList<UserWithPlace> expectedResult)
    {
        if (result == null)
        {
            return false;
        }

        List<UserWithPlace> resultList;
        try
        {
            resultList = result.ToList();
        }
        catch
        {
            return false;
        }

        var expectedResultList = expectedResult.ToList();
        if (resultList.Count != expectedResultList.Count)
        {
            return false;
        }

        foreach (var expectedResultUser in expectedResultList)
        {
            // Я тут поправил, а то rider ругался, не nullable
            var resultUser = resultList.FirstOrDefault(e => e.UserId == expectedResultUser.UserId);
            if (resultUser == null || resultUser.Place != expectedResultUser.Place)
            {
                return false;
            }
        }

        return true;
    }

    #endregion
}
