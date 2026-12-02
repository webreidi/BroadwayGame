namespace BroadwayGame.Game;

public enum Effect { None, Row, Column, Burst, Spotlight }

public record Tile(int Kind, Effect Effect = Effect.None);

public record Show(string Name, string Subtitle, int Target, int Moves, string Accent);

public sealed class ShowGame
{
    public const int Size = 8;
    public static readonly Show[] Shows =
    [
        new("The Phantom of the Opera", "A night at the opera", 1500, 20, "phantom"),
        new("Wicked", "A little bit of magic", 2200, 22, "wicked"),
        new("Hamilton", "History takes the stage", 3000, 24, "hamilton"),
        new("The Lion King", "A roar of applause", 3800, 25, "lion")
    ];

    private readonly Random random = new();
    public Tile[,] Board { get; private set; } = new Tile[Size, Size];
    public int Level { get; private set; }
    public int Unlocked { get; private set; }
    public int Score { get; private set; }
    public int MovesLeft { get; private set; }
    public bool Won => Score >= CurrentShow.Target;
    public bool Lost => MovesLeft == 0 && !Won;
    public Show CurrentShow => Shows[Level];
    public string Message { get; private set; } = "Choose two neighboring tiles to swap.";

    public ShowGame() => Start(0);

    public void Start(int level)
    {
        if (level < 0 || level > Unlocked || level >= Shows.Length) return;
        Level = level;
        Score = 0;
        MovesLeft = CurrentShow.Moves;
        Message = "Choose two neighboring tiles to swap.";
        NewBoard();
    }

    private void NewBoard()
    {
        do
        {
            Board = new Tile[Size, Size];
            for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
            {
                int kind;
                do kind = random.Next(6);
                while ((c >= 2 && Board[r, c - 1].Kind == kind && Board[r, c - 2].Kind == kind) ||
                       (r >= 2 && Board[r - 1, c].Kind == kind && Board[r - 2, c].Kind == kind));
                Board[r, c] = new Tile(kind);
            }
        } while (!HasMove());
    }

    public bool Swap(int r1, int c1, int r2, int c2)
    {
        if (Won || Lost || Math.Abs(r1 - r2) + Math.Abs(c1 - c2) != 1) return false;
        var first = Board[r1, c1];
        var second = Board[r2, c2];
        Exchange(r1, c1, r2, c2);

        var matches = FindMatches();
        bool spotlight = first.Effect == Effect.Spotlight || second.Effect == Effect.Spotlight;
        bool specialPair = first.Effect != Effect.None && second.Effect != Effect.None;
        if (matches.Count == 0 && !spotlight && !specialPair)
        {
            Exchange(r1, c1, r2, c2);
            Message = "That swap doesn't make a match. Try another!";
            return false;
        }

        MovesLeft--;
        var initial = new HashSet<(int, int)>();
        var usedSpotlights = new HashSet<(int, int)>();
        if (spotlight)
        {
            var other = first.Effect == Effect.Spotlight ? second : first;
            for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
                if (other.Effect == Effect.Spotlight || Board[r, c].Kind == other.Kind)
                    initial.Add((r, c));
            initial.Add((r1, c1));
            initial.Add((r2, c2));
            if (first.Effect == Effect.Spotlight) usedSpotlights.Add((r2, c2));
            if (second.Effect == Effect.Spotlight) usedSpotlights.Add((r1, c1));
        }
        else if (specialPair)
        {
            initial.Add((r1, c1));
            initial.Add((r2, c2));
        }

        int chain = 0;
        while (matches.Count > 0 || initial.Count > 0)
        {
            chain++;
            Resolve(matches, initial, usedSpotlights, (r2, c2), (r1, c1), chain);
            initial.Clear();
            usedSpotlights.Clear();
            matches = FindMatches();
        }

        if (Won)
        {
            Unlocked = Math.Max(Unlocked, Math.Min(Level + 1, Shows.Length - 1));
            Message = "Bravo! You've reached the score goal.";
        }
        else if (Lost) Message = "The curtain has fallen. Try this show again!";
        else if (!HasMove())
        {
            NewBoard();
            Message = "No moves left on the board, so the cast has been reshuffled.";
        }
        else Message = chain > 1 ? $"Encore! {chain} cascades!" : "A show-stopping match!";
        return true;
    }

    private void Exchange(int r1, int c1, int r2, int c2) =>
        (Board[r1, c1], Board[r2, c2]) = (Board[r2, c2], Board[r1, c1]);

    private List<List<(int r, int c)>> FindMatches()
    {
        var runs = new List<List<(int, int)>>();
        for (int direction = 0; direction < 2; direction++)
        for (int line = 0; line < Size; line++)
        {
            int start = 0;
            while (start < Size)
            {
                var tile = direction == 0 ? Board[line, start] : Board[start, line];
                int end = start + 1;
                while (end < Size)
                {
                    var next = direction == 0 ? Board[line, end] : Board[end, line];
                    if (tile.Effect == Effect.Spotlight || next.Effect == Effect.Spotlight || tile.Kind != next.Kind) break;
                    end++;
                }
                if (tile.Effect != Effect.Spotlight && end - start >= 3)
                {
                    var run = new List<(int, int)>();
                    for (int i = start; i < end; i++)
                        run.Add(direction == 0 ? (line, i) : (i, line));
                    runs.Add(run);
                }
                start = end;
            }
        }
        return runs;
    }

    private void Resolve(List<List<(int r, int c)>> runs, HashSet<(int, int)> initial, HashSet<(int, int)> usedSpotlights,
        (int r, int c) preferred, (int r, int c) alternate, int chain)
    {
        var cleared = new HashSet<(int, int)>(initial);
        foreach (var run in runs) cleared.UnionWith(run);

        // Create one special per connected match, favoring the tile just swapped.
        var creations = new Dictionary<(int, int), Tile>();
        var remaining = new List<List<(int r, int c)>>(runs);
        while (remaining.Count > 0)
        {
            var group = new List<List<(int r, int c)>> { remaining[0] };
            remaining.RemoveAt(0);
            var cells = new HashSet<(int, int)>(group[0]);
            bool added;
            do
            {
                added = false;
                for (int i = remaining.Count - 1; i >= 0; i--)
                {
                    if (!remaining[i].Any(cells.Contains)) continue;
                    cells.UnionWith(remaining[i]);
                    group.Add(remaining[i]);
                    remaining.RemoveAt(i);
                    added = true;
                }
            } while (added);

            var longest = group.MaxBy(run => run.Count)!;
            Effect effect = longest.Count >= 5 ? Effect.Spotlight :
                group.Count > 1 ? Effect.Burst :
                longest.Count == 4 ? (longest[0].r == longest[1].r ? Effect.Row : Effect.Column) : Effect.None;
            if (effect == Effect.None) continue;
            var position = cells.Contains(preferred) ? preferred : cells.Contains(alternate) ? alternate : longest[longest.Count / 2];
            // Existing specials take precedence over creating a new one.
            if (Board[position.r, position.c].Effect == Effect.None && !initial.Contains(position))
                creations[position] = new Tile(Board[position.r, position.c].Kind, effect);
        }

        var queue = new Queue<(int r, int c)>(cleared);
        var activated = new HashSet<(int, int)>();
        var hitBySpecial = new HashSet<(int, int)>();
        while (queue.TryDequeue(out var position))
        {
            var tile = Board[position.r, position.c];
            if (tile.Effect == Effect.None || usedSpotlights.Contains(position) || !activated.Add(position)) continue;
            for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
            {
                bool hit = tile.Effect switch
                {
                    Effect.Row => r == position.r,
                    Effect.Column => c == position.c,
                    Effect.Burst => Math.Abs(r - position.r) <= 1 && Math.Abs(c - position.c) <= 1,
                    Effect.Spotlight => Board[r, c].Kind == tile.Kind,
                    _ => false
                };
                if (!hit) continue;
                hitBySpecial.Add((r, c));
                if (cleared.Add((r, c))) queue.Enqueue((r, c));
            }
        }

        foreach (var position in creations.Keys.ToArray())
            if (initial.Contains(position) || hitBySpecial.Contains(position)) creations.Remove(position);
        cleared.ExceptWith(creations.Keys);
        Score += cleared.Count * 60 * chain;
        foreach (var (position, tile) in creations) Board[position.Item1, position.Item2] = tile;

        for (int c = 0; c < Size; c++)
        {
            int destination = Size - 1;
            for (int r = Size - 1; r >= 0; r--)
                if (!cleared.Contains((r, c))) Board[destination--, c] = Board[r, c];
            while (destination >= 0) Board[destination--, c] = new Tile(random.Next(6));
        }
    }

    private bool HasMove()
    {
        for (int r = 0; r < Size; r++)
        for (int c = 0; c < Size; c++)
        foreach (var (dr, dc) in new[] { (0, 1), (1, 0) })
        {
            int nr = r + dr, nc = c + dc;
            if (nr >= Size || nc >= Size) continue;
            if (Board[r, c].Effect == Effect.Spotlight || Board[nr, nc].Effect == Effect.Spotlight ||
                (Board[r, c].Effect != Effect.None && Board[nr, nc].Effect != Effect.None)) return true;
            Exchange(r, c, nr, nc);
            bool found = FindMatches().Count > 0;
            Exchange(r, c, nr, nc);
            if (found) return true;
        }
        return false;
    }
}
