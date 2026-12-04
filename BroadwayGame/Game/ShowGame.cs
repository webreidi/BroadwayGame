namespace BroadwayGame.Game;

public enum Effect { None, Row, Column, Burst, Spotlight }

public record Tile(int Kind, Effect Effect = Effect.None);

public record ShowItem(string Symbol, string Name);

public record Show(string Name, string Subtitle, int Target, int Moves, ShowItem[] Items);

public record Move(int Row, int Column, int OtherRow, int OtherColumn);

public sealed class ShowGame
{
    public const int Size = 8;
    public static readonly Show[] Shows =
    [
        new("The Phantom of the Opera", "A night at the opera", 6000, 20,
            [new("🎭", "Opera mask"), new("🌹", "Red rose"), new("🕯️", "Candle"), new("🎼", "Music score"), new("💍", "Ring"), new("🚣", "Gondola")]),
        new("Wicked", "A little bit of magic", 9000, 22,
            [new("🧙", "Witch"), new("🧹", "Broomstick"), new("📗", "Spell book"), new("🫧", "Glinda's bubble"), new("💚", "Emerald heart"), new("✨", "Magic sparks")]),
        new("Hamilton", "History takes the stage", 12000, 24,
            [new("🪶", "Quill"), new("📜", "Revolutionary letter"), new("⭐", "Revolution star"), new("👑", "King's crown"), new("🥁", "Marching drum"), new("✉️", "Sealed dispatch")]),
        new("The Lion King", "A roar of applause", 15000, 25,
            [new("🦁", "Lion"), new("🐾", "Paw print"), new("☀️", "Savanna sun"), new("🌿", "Savanna leaves"), new("🐗", "Warthog"), new("🪲", "Grub")]),
        new("Beetlejuice", "A delightfully spooky spectacle", 16500, 30,
            [new("👻", "Ghost sheet"), new("🪦", "Gravestone"), new("🕯️", "Candle"), new("🎭", "Stage mask"), new("🟪", "Purple curtain"), new("🦋", "Night moth")]),
        new("Les Misérables", "A song of hope and change", 18000, 31,
            [new("🚩", "Red flag"), new("🕯️", "Candle"), new("🌹", "Rose"), new("🎼", "Sheet music"), new("🪙", "Coin"), new("🧱", "Stone block")]),
        new("Chicago", "All that jazz", 19500, 32,
            [new("🎩", "Bowler hat"), new("🪶", "Feather"), new("🎙️", "Microphone"), new("🎟️", "Theater ticket"), new("✨", "Spotlight spark"), new("🎷", "Saxophone")]),
        new("Mamma Mia!", "A little island sunshine", 20000, 34,
            [new("🪩", "Disco ball"), new("🎸", "Guitar"), new("🌼", "Island flower"), new("☀️", "Sunshine"), new("🎤", "Microphone"), new("👡", "Dance sandal")]),
        new("Mean Girls", "Pink props and big Broadway energy", 21500, 36,
            [new("🩷", "Pink sweater"), new("👑", "Tiara"), new("📓", "Notebook"), new("💄", "Lipstick"), new("🥤", "Milkshake"), new("📐", "Math book")]),
        new("Aladdin", "A whole new stage of magic", 22700, 38,
            [new("🪔", "Lamp"), new("🧞", "Genie's bottle"), new("🧞‍♂️", "Magic plume"), new("🏰", "Palace"), new("💎", "Jewel"), new("🕌", "Golden dome")]),
        new("Annie", "Tomorrow is another show", 23900, 40,
            [new("🧣", "Red scarf"), new("🐶", "Dog collar"), new("⌚", "Pocket watch"), new("☂️", "Umbrella"), new("🎼", "Sheet music"), new("🏙️", "City skyline")]),
        new("Cats", "A purr-fect night at the theater", 25100, 42,
            [new("🐾", "Paw print"), new("🧶", "Yarn ball"), new("🐟", "Fishbone"), new("🌙", "Moon"), new("🎀", "Ribbon"), new("🎩", "Top hat")]),
        new("Dear Evan Hansen", "Every note finds its way", 26300, 44,
            [new("👕", "Blue shirt"), new("🌳", "Paper tree"), new("🎒", "Backpack"), new("✉️", "Letter"), new("📓", "Yearbook"), new("🎟️", "Wristband")]),
        new("Frozen", "A flurry of Broadway sparkle", 27500, 46,
            [new("❄️", "Snowflake"), new("🧊", "Ice crystal"), new("🧤", "Glove"), new("🧣", "Winter scarf"), new("⛄", "Snowman"), new("🪻", "Winter flower")]),
        new("Hairspray", "Big hair and bigger dance numbers", 28700, 48,
            [new("💇", "Hairbrush"), new("🎙️", "Microphone"), new("📺", "Television"), new("🎶", "Vinyl record"), new("👞", "Dance shoe"), new("🪮", "Comb")]),
        new("Into the Woods", "A storybook stage adventure", 29900, 50,
            [new("🧺", "Basket"), new("🌱", "Beanstalk"), new("👠", "Golden slipper"), new("🧥", "Red cape"), new("👑", "Crown"), new("🏮", "Lantern")]),
        new("Moulin Rouge!", "A dazzling night in Paris", 31100, 52,
            [new("🎡", "Windmill"), new("🎀", "Red curtain"), new("💎", "Stage jewel"), new("🪶", "Feather boa"), new("🥂", "Champagne glass"), new("👠", "Dance shoe")]),
        new("Newsies", "Extra! Extra! Match all about it", 32300, 54,
            [new("📰", "Newspaper"), new("🧢", "Press cap"), new("🪙", "Coin"), new("📣", "Megaphone"), new("🖨️", "Printing press"), new("👜", "Satchel")]),
        new("Rent", "A city chorus takes the stage", 33500, 56,
            [new("🎸", "Guitar"), new("🕯️", "Candle"), new("📷", "Camera"), new("📻", "Radio"), new("☕", "Coffee cup"), new("🎟️", "Ticket stub")]),
        new("Six", "Six voices, one royal concert", 34000, 58,
            [new("👑", "Crown"), new("🎤", "Microphone"), new("📿", "Necklace"), new("🪞", "Hand mirror"), new("🪭", "Concert fan"), new("🌹", "Rose")]),
        new("The Book of Mormon", "A journey of notes and maps", 34500, 60,
            [new("👔", "Tie"), new("🧳", "Suitcase"), new("🗺️", "Map"), new("📖", "Travel book"), new("🚲", "Bicycle"), new("🎒", "Backpack")]),
        new("The Sound of Music", "A bright note on the mountaintop", 35000, 62,
            [new("🎼", "Music sheet"), new("🏔️", "Mountain"), new("🎭", "Stage curtain"), new("🎸", "Guitar"), new("🌼", "Alpine flower"), new("🎶", "Music box")]),
        new("Sweeney Todd", "A barber-shop tale of mystery", 36000, 64,
            [new("💈", "Barber pole"), new("✂️", "Shears"), new("🥧", "Pie"), new("🫖", "Teapot"), new("🪞", "Mirror"), new("🕯️", "Candle")])
    ];

    private readonly Random random;
    public Tile[,] Board { get; private set; } = new Tile[Size, Size];
    public int Level { get; private set; }
    public int Unlocked { get; private set; }
    public int Score { get; private set; }
    public int MovesLeft { get; private set; }
    public bool Won => Score >= CurrentShow.Target;
    public bool Lost => MovesLeft == 0 && !Won;
    public IReadOnlyList<Show> LevelShows { get; }
    public Show CurrentShow => LevelShows[Level];
    public string Message { get; private set; } = "Choose two neighboring tiles to swap.";

    public ShowGame(Random? random = null, Random? showOrderRandom = null)
    {
        this.random = random ?? new Random();
        var themes = Shows.ToArray();
        // Show order uses its own random source so gameplay randomness is unaffected by the theme shuffle.
        (showOrderRandom ?? new Random()).Shuffle(themes);
        // Each level keeps its slot's target and moves so difficulty still ramps up.
        LevelShows = Array.AsReadOnly(themes.Select((show, level) =>
            show with { Target = Shows[level].Target, Moves = Shows[level].Moves }).ToArray());
        Start(0);
    }

    public void Start(int level)
    {
        if (level < 0 || level >= Shows.Length)
            throw new ArgumentOutOfRangeException(nameof(level));
        if (level > Unlocked)
            throw new InvalidOperationException("Complete the previous show to unlock this level.");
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
                    do kind = random.Next(CurrentShow.Items.Length);
                    while ((c >= 2 && Board[r, c - 1].Kind == kind && Board[r, c - 2].Kind == kind) ||
                           (r >= 2 && Board[r - 1, c].Kind == kind && Board[r - 2, c].Kind == kind));
                    Board[r, c] = new Tile(kind);
                }
        } while (FindMove() is null);
    }

    private void ReshuffleBoard()
    {
        var tiles = Board.Cast<Tile>().ToArray();
        do
        {
            random.Shuffle(tiles);
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    Board[r, c] = tiles[r * Size + c];
        } while (FindMatches().Count > 0 || FindMove() is null);
    }

    public bool Swap(int r1, int c1, int r2, int c2)
    {
        if (!InBounds(r1, c1) || !InBounds(r2, c2))
            throw new ArgumentOutOfRangeException(nameof(r1), "Tile coordinates must be inside the board.");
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
        var suppressedEffects = new HashSet<(int, int)>();
        var repeatBlasts = new List<(int r, int c, int radius)>();
        if (spotlight)
        {
            var other = first.Effect == Effect.Spotlight ? second : first;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (other.Effect == Effect.Spotlight || Board[r, c].Kind == other.Kind)
                    {
                        if (other.Effect is Effect.Row or Effect.Column or Effect.Burst)
                            Board[r, c] = new Tile(other.Kind, other.Effect == Effect.Burst
                                ? Effect.Burst : random.Next(2) == 0 ? Effect.Row : Effect.Column);
                        initial.Add((r, c));
                    }
            initial.Add((r1, c1));
            initial.Add((r2, c2));
            if (first.Effect == Effect.Spotlight) suppressedEffects.Add((r2, c2));
            if (second.Effect == Effect.Spotlight) suppressedEffects.Add((r1, c1));
        }
        else if (specialPair)
        {
            suppressedEffects.UnionWith([(r1, c1), (r2, c2)]);
            bool firstLine = first.Effect is Effect.Row or Effect.Column;
            bool secondLine = second.Effect is Effect.Row or Effect.Column;
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                {
                    bool hit = firstLine && secondLine ? r == r2 || c == c2 :
                        firstLine || secondLine ? Math.Abs(r - r2) <= 1 || Math.Abs(c - c2) <= 1 :
                        Math.Abs(r - r2) <= 2 && Math.Abs(c - c2) <= 2;
                    if (hit) initial.Add((r, c));
                }
            if (!firstLine && !secondLine) repeatBlasts.Add((r2, c2, 2));
            initial.Add((r1, c1));
            initial.Add((r2, c2));
        }

        int chain = 0;
        while (matches.Count > 0 || initial.Count > 0)
        {
            chain++;
            Resolve(matches, initial, suppressedEffects, repeatBlasts, (r2, c2), (r1, c1), chain);
            initial.Clear();
            suppressedEffects.Clear();
            foreach (var (row, column, radius) in repeatBlasts)
                for (int r = Math.Max(0, row - radius); r <= Math.Min(Size - 1, row + radius); r++)
                    for (int c = Math.Max(0, column - radius); c <= Math.Min(Size - 1, column + radius); c++)
                        initial.Add((r, c));
            repeatBlasts.Clear();
            matches = FindMatches();
        }

        if (Won)
        {
            Unlocked = Math.Max(Unlocked, Math.Min(Level + 1, Shows.Length - 1));
            Message = "Bravo! You've reached the score goal.";
        }
        else if (Lost) Message = "The curtain has fallen. Try this show again!";
        else if (FindMove() is null)
        {
            ReshuffleBoard();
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

    private void Resolve(List<List<(int r, int c)>> runs, HashSet<(int, int)> initial, HashSet<(int, int)> suppressedEffects,
        List<(int r, int c, int radius)> repeatBlasts,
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
            if (tile.Effect == Effect.None || suppressedEffects.Contains(position) || !activated.Add(position)) continue;
            if (tile.Effect == Effect.Burst) repeatBlasts.Add((position.r, position.c, 1));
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
            while (destination >= 0) Board[destination--, c] = new Tile(random.Next(CurrentShow.Items.Length));
        }
    }

    private static bool InBounds(int row, int column) =>
        row >= 0 && row < Size && column >= 0 && column < Size;

    public Move? FindMove()
    {
        if (Won || Lost) return null;
        for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
                foreach (var (dr, dc) in new[] { (0, 1), (1, 0) })
                {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= Size || nc >= Size) continue;
                    if (Board[r, c].Effect == Effect.Spotlight || Board[nr, nc].Effect == Effect.Spotlight ||
                        (Board[r, c].Effect != Effect.None && Board[nr, nc].Effect != Effect.None))
                        return new Move(r, c, nr, nc);
                    Exchange(r, c, nr, nc);
                    bool found = FindMatches().Count > 0;
                    Exchange(r, c, nr, nc);
                    if (found) return new Move(r, c, nr, nc);
                }
        return null;
    }
}
