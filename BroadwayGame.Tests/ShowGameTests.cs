using BroadwayGame.Game;
using Xunit;

namespace BroadwayGame.Tests;

public sealed class ShowGameTests
{
    [Fact]
    public void FreshBoardsAreStableAndHintsAreLegalWithoutChangingState()
    {
        for (int seed = 0; seed < 30; seed++)
        {
            var game = new ShowGame(new Random(seed));
            AssertStable(game);
            var before = game.Board.Cast<Tile>().ToArray();
            var move = Assert.IsType<Move>(game.FindMove());
            Assert.Equal(before, game.Board.Cast<Tile>());
            Assert.Equal(0, game.Score);
            Assert.Equal(game.CurrentShow.Moves, game.MovesLeft);
            Assert.True(game.Swap(move.Row, move.Column, move.OtherRow, move.OtherColumn));
            Assert.Equal(game.CurrentShow.Moves - 1, game.MovesLeft);
            Assert.True(game.Score >= 180);
            AssertStable(game);
        }
    }

    [Fact]
    public void InvalidSwapsPreserveBoardScoreAndMoves()
    {
        var game = PatternBoard();
        var board = game.Board;
        var before = game.Board.Cast<Tile>().ToArray();
        Assert.False(game.Swap(0, 0, 0, 1));
        Assert.False(game.Swap(0, 0, 2, 0));
        Assert.False(game.Swap(0, 0, 1, 1));
        Assert.False(game.Swap(0, 0, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => game.Swap(-1, 0, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => game.Swap(7, 7, 8, 7));
        Assert.Same(board, game.Board);
        Assert.All(Enumerable.Range(0, before.Length), i => Assert.Same(before[i], game.Board[i / ShowGame.Size, i % ShowGame.Size]));
        Assert.Equal(game.CurrentShow.Moves, game.MovesLeft);
        Assert.Equal(0, game.Score);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MatchesAndCascadesKeepUnclearedTilesAndOnlyRefillAffectedColumns(bool cascade)
    {
        var random = new RefillRandom();
        var game = new ShowGame(random);
        FillPattern(game);
        game.Board[7, 7] = new Tile(3, Effect.Spotlight);
        game.Board[7, 1] = new Tile(0);
        game.Board[7, 2] = new Tile(0);
        game.Board[7, 3] = new Tile(5);
        game.Board[6, 3] = new Tile(0);
        var board = game.Board;
        var before = (Tile[,])board.Clone();
        random.Refills = new Queue<int>(cascade ? [1, 1, 1, 2, 3, 4] : [1, 2, 3]);

        Assert.True(game.Swap(6, 3, 7, 3));

        Assert.Same(board, game.Board);
        Assert.Equal(cascade ? 540 : 180, game.Score);
        Assert.Equal(game.CurrentShow.Moves - 1, game.MovesLeft);
        Assert.Empty(random.Refills);
        for (int r = 0; r < ShowGame.Size; r++)
            for (int c = 0; c < ShowGame.Size; c++)
                if (c is < 1 or > 3)
                    Assert.Same(before[r, c], game.Board[r, c]);
                else if (r > 0)
                    Assert.Same((r, c) == (7, 3) ? before[7, 3] : before[r - 1, c], game.Board[r, c]);
        AssertStable(game);
        Assert.NotNull(game.FindMove());
    }

    [Fact]
    public void DeadBoardReshufflesSurvivingTilesInsteadOfStartingANewBoard()
    {
        var random = new RefillRandom();
        var game = new ShowGame(random);
        FillPattern(game);
        game.Board[7, 7] = new Tile(3, Effect.Row);
        Assert.Null(game.FindMove());
        game.Board[0, 0] = new Tile(2);
        game.Board[0, 1] = new Tile(1);
        game.Board[2, 0] = new Tile(1);
        var board = game.Board;
        var survivors = Cells(game, (r, c) => (r, c) != (0, 1) && (r, c) != (1, 0) && (r, c) != (2, 0));
        // These refills restore the dead pattern exactly, forcing the recovery path.
        random.Refills = new Queue<int>([2, 1, 0]);

        Assert.True(game.Swap(0, 0, 0, 1));

        Assert.Same(board, game.Board);
        Assert.All(survivors, tile => Assert.Contains(game.Board.Cast<Tile>(), current => ReferenceEquals(tile, current)));
        Assert.Equal(180, game.Score);
        Assert.Equal(game.CurrentShow.Moves - 1, game.MovesLeft);
        Assert.Contains("reshuffled", game.Message);
        AssertStable(game);
        Assert.NotNull(game.FindMove());
    }

    [Theory]
    [InlineData(3, Effect.None)]
    [InlineData(4, Effect.Row)]
    [InlineData(5, Effect.Spotlight)]
    public void StraightMatchesCreateTheAppropriateSpecial(int length, Effect expected)
    {
        var game = PatternBoard();
        for (int c = 1; c <= length; c++) game.Board[7, c] = new Tile(0);
        game.Board[7, 3] = new Tile(5);
        game.Board[6, 3] = new Tile(0);

        Assert.True(game.Swap(6, 3, 7, 3));

        Assert.Equal(expected, game.Board[7, 3].Effect);
        AssertStable(game);
    }

    [Fact]
    public void IntersectingMatchesCreateABurst()
    {
        var game = PatternBoard();
        game.Board[5, 3] = new Tile(1);
        game.Board[5, 4] = new Tile(0);
        game.Board[6, 3] = new Tile(0);
        for (int c = 2; c <= 4; c++) game.Board[7, c] = new Tile(0);

        Assert.True(game.Swap(5, 4, 5, 3));

        Assert.Contains(game.Board.Cast<Tile>(), tile => tile.Effect == Effect.Burst);
        AssertStable(game);
    }

    [Theory]
    [InlineData(Effect.Row, Effect.Row)]
    [InlineData(Effect.Column, Effect.Column)]
    [InlineData(Effect.Row, Effect.Column)]
    public void TwoLineSpecialsClearACrossRegardlessOfOrientation(Effect first, Effect second)
    {
        var game = PatternBoard();
        game.Board[3, 2] = new Tile(0, first);
        game.Board[3, 3] = new Tile(1, second);
        var cross = Cells(game, (r, c) => r == 3 || c == 3);

        Assert.True(game.Swap(3, 2, 3, 3));

        AssertCleared(game, cross);
        AssertStable(game);
    }

    [Theory]
    [InlineData(Effect.Row, Effect.Burst)]
    [InlineData(Effect.Burst, Effect.Column)]
    public void LineAndBurstClearThreeRowsAndThreeColumns(Effect first, Effect second)
    {
        var game = PatternBoard();
        game.Board[3, 2] = new Tile(0, first);
        game.Board[3, 3] = new Tile(1, second);
        var area = Cells(game, (r, c) => Math.Abs(r - 3) <= 1 || Math.Abs(c - 3) <= 1);

        Assert.True(game.Swap(3, 2, 3, 3));

        AssertCleared(game, area);
        AssertStable(game);
    }

    [Fact]
    public void TwoBurstsClearALargerAreaTwice()
    {
        var game = PatternBoard();
        game.Board[3, 2] = new Tile(0, Effect.Burst);
        game.Board[3, 3] = new Tile(1, Effect.Burst);
        var area = Cells(game, (r, c) => Math.Abs(r - 3) <= 2 && Math.Abs(c - 3) <= 2);

        Assert.True(game.Swap(3, 2, 3, 3));

        AssertCleared(game, area);
        Assert.True(game.Score >= 25 * 60 + 25 * 60 * 2);
        AssertStable(game);
    }

    [Fact]
    public void MatchedBurstExplodesAgainAfterGravity()
    {
        var game = PatternBoard();
        game.Board[7, 1] = new Tile(0);
        game.Board[7, 2] = new Tile(0, Effect.Burst);
        game.Board[7, 3] = new Tile(5);
        game.Board[6, 3] = new Tile(0);
        var fallingTile = game.Board[5, 2];

        Assert.True(game.Swap(6, 3, 7, 3));

        AssertCleared(game, [fallingTile]);
        Assert.True(game.Score >= 6 * 60 + 6 * 60 * 2);
        AssertStable(game);
    }

    [Fact]
    public void SpotlightClearsTheSwappedKind()
    {
        var game = PatternBoard();
        game.Board[3, 2] = new Tile(0, Effect.Spotlight);
        var target = game.Board[3, 3].Kind;
        var matching = Cells(game, (r, c) => game.Board[r, c].Kind == target);

        Assert.True(game.Swap(3, 2, 3, 3));

        AssertCleared(game, matching);
        AssertStable(game);
    }

    [Theory]
    [InlineData(Effect.Row)]
    [InlineData(Effect.Column)]
    [InlineData(Effect.Burst)]
    public void SpotlightTransformsMatchingPropsIntoSpecials(Effect effect)
    {
        var game = PatternBoard();
        game.Board[3, 2] = new Tile(0, Effect.Spotlight);
        game.Board[3, 3] = new Tile(1, effect);
        // A matching prop at the bottom must blast a different kind beside it.
        game.Board[7, 3] = new Tile(1);
        var neighbor = game.Board[7, 4];

        Assert.True(game.Swap(3, 2, 3, 3));

        AssertCleared(game, [neighbor]);
        AssertStable(game);
    }

    [Fact]
    public void TwoSpotlightsClearTheEntireBoard()
    {
        var game = PatternBoard();
        game.Board[3, 2] = new Tile(0, Effect.Spotlight);
        game.Board[3, 3] = new Tile(1, Effect.Spotlight);
        var original = game.Board.Cast<Tile>().ToArray();

        Assert.True(game.Swap(3, 2, 3, 3));

        AssertCleared(game, original);
        Assert.True(game.Score >= 64 * 60);
        AssertStable(game);
    }

    [Fact]
    public void WinningUnlocksTheNextShowAndRestartKeepsUnlocks()
    {
        var game = PatternBoard();
        Assert.Throws<InvalidOperationException>(() => game.Start(1));
        for (int level = 0; level < ShowGame.Shows.Length; level++)
        {
            if (level > 0) game.Start(level);
            while (!game.Won)
            {
                game.Board[3, 2] = new Tile(0, Effect.Spotlight);
                game.Board[3, 3] = new Tile(1, Effect.Spotlight);
                Assert.True(game.Swap(3, 2, 3, 3));
            }
            Assert.Equal(Math.Min(level + 1, ShowGame.Shows.Length - 1), game.Unlocked);
            Assert.Null(game.FindMove());
            Assert.False(game.Swap(0, 0, 0, 1));
        }
        game.Start(0);
        Assert.Equal(ShowGame.Shows.Length - 1, game.Unlocked);
        Assert.Equal(0, game.Score);
        Assert.False(game.Won);
        AssertStable(game);
    }

    [Fact]
    public void TwentyThreeShowsIncludeFifteenNewShowsWithMeanGirlsAndSixPropsEach()
    {
        Assert.Equal(23, ShowGame.Shows.Length);
        Assert.Equal(
            ["Mean Girls", "Aladdin", "Annie", "Cats", "Dear Evan Hansen", "Frozen", "Hairspray", "Into the Woods",
             "Moulin Rouge!", "Newsies", "Rent", "Six", "The Book of Mormon", "The Sound of Music", "Sweeney Todd"],
            ShowGame.Shows.Skip(8).Select(show => show.Name));
        Assert.Equal(ShowGame.Shows.Length, ShowGame.Shows.Select(show => show.Name).Distinct().Count());
        Assert.All(ShowGame.Shows, show => Assert.Equal(6, show.Items.Length));
    }

    [Fact]
    public void ShowsAreRandomlyAssignedToLevelsWhileDifficultyStaysByLevel()
    {
        var first = new ShowGame(new Random(1), new Random(1));
        var second = new ShowGame(new Random(1), new Random(2));

        Assert.Equal(
            ShowGame.Shows.Select(show => show.Name).Order(),
            first.LevelShows.Select(show => show.Name).Order());
        Assert.NotEqual(
            first.LevelShows.Select(show => show.Name),
            second.LevelShows.Select(show => show.Name));
        Assert.Equal(ShowGame.Shows.Select(show => (show.Target, show.Moves)), first.LevelShows.Select(show => (show.Target, show.Moves)));
        Assert.All(first.LevelShows, show => Assert.Same(ShowGame.Shows.Single(s => s.Name == show.Name).Items, show.Items));
        Assert.Same(first.LevelShows[0], first.CurrentShow);
    }

    [Fact]
    public void FullTourCanBeCompletedUsingOnlyLegalSwaps()
    {
        var game = new ShowGame(new Random(2026));
        for (int level = 0; level < ShowGame.Shows.Length; level++)
        {
            int bestScore = 0;
            for (int attempt = 0; attempt < 100; attempt++)
            {
                game.Start(level);
                while (!game.Won && !game.Lost)
                {
                    var move = Assert.IsType<Move>(game.FindMove());
                    Assert.True(game.Swap(move.Row, move.Column, move.OtherRow, move.OtherColumn));
                    AssertStable(game);
                }
                bestScore = Math.Max(bestScore, game.Score);
                if (game.Won) break;
            }
            Assert.True(game.Won, $"Show {level + 1} could not be completed; best score was {bestScore} of {game.CurrentShow.Target}.");
        }
    }

    [Fact]
    public void ExhaustingMovesEndsTheShowWithoutUnlockingNextLevel()
    {
        var game = PatternBoard();
        for (int turn = 0; turn < game.CurrentShow.Moves; turn++)
        {
            FillPattern(game);
            game.Board[7, 1] = new Tile(0);
            game.Board[7, 2] = new Tile(0);
            game.Board[7, 3] = new Tile(5);
            game.Board[6, 3] = new Tile(0);
            Assert.True(game.Swap(6, 3, 7, 3));
        }
        Assert.True(game.Lost);
        Assert.Equal(0, game.Unlocked);
        Assert.Null(game.FindMove());
        Assert.False(game.Swap(0, 0, 0, 1));
    }

    private static ShowGame PatternBoard()
    {
        var game = new ShowGame(new Random(42));
        FillPattern(game);
        return game;
    }

    private static void FillPattern(ShowGame game)
    {
        for (int r = 0; r < ShowGame.Size; r++)
            for (int c = 0; c < ShowGame.Size; c++)
                game.Board[r, c] = new Tile((r + 2 * c) % 6);
    }

    private static Tile[] Cells(ShowGame game, Func<int, int, bool> predicate) =>
        (from r in Enumerable.Range(0, ShowGame.Size)
         from c in Enumerable.Range(0, ShowGame.Size)
         where predicate(r, c)
         select game.Board[r, c]).ToArray();

    private static void AssertCleared(ShowGame game, Tile[] original) =>
        Assert.All(original, tile => Assert.DoesNotContain(game.Board.Cast<Tile>(), current => ReferenceEquals(tile, current)));

    private static void AssertStable(ShowGame game)
    {
        for (int r = 0; r < ShowGame.Size; r++)
            for (int c = 0; c < ShowGame.Size; c++)
            {
                var tile = game.Board[r, c];
                Assert.InRange(tile.Kind, 0, game.CurrentShow.Items.Length - 1);
                if (tile.Effect == Effect.Spotlight) continue;
                if (c >= 2)
                    Assert.False(Same(tile, game.Board[r, c - 1]) && Same(tile, game.Board[r, c - 2]));
                if (r >= 2)
                    Assert.False(Same(tile, game.Board[r - 1, c]) && Same(tile, game.Board[r - 2, c]));
            }
    }

    private static bool Same(Tile first, Tile second) =>
        second.Effect != Effect.Spotlight && first.Kind == second.Kind;

    private sealed class RefillRandom() : Random(42)
    {
        public Queue<int> Refills { get; set; } = new();

        public override int Next(int maxValue) => Refills.TryDequeue(out var kind) ? kind : base.Next(maxValue);
    }
}
