using AI.Engine;

// Minimal test runner: each case throws on failure; exit code is the number of failures.
var cases = new List<(string Id, Action Body)>
{
    ("TC-OAQ-01 bàn cờ khởi tạo đúng 50 dân và 2 quan", () =>
    {
        var board = OAnQuanRules.CreateInitialBoard();
        Assert.Equal(50, board.Sum(p => p.Dan));
        Assert.Equal(2, board.Sum(p => p.Quan));
        Assert.Equal(1, board[0].Quan);
        Assert.Equal(1, board[6].Quan);
        Assert.Equal(5, board[3].Dan);
    }),

    ("TC-OAQ-02 rải, bốc tiếp và ăn một ô", () =>
    {
        var board = OAnQuanRules.CreateInitialBoard();
        var scores = NewScores();
        int gained = OAnQuanRules.ApplyMove(board, scores, 1, +1, 0);
        // Sow 1 -> 2..6, pick up pit 7, sow 8..11,0; pit 1 is empty so pit 2 (6 stones) is captured.
        Assert.Equal(6, gained);
        Assert.Equal(6, scores[0].DanCaptured);
        Assert.Equal(0, board[2].Dan);
        Assert.Equal(6, board[3].Dan);
        Assert.Equal(1, board[0].Dan);
        Assert.Equal(1, board[6].Dan);
        Assert.Equal(0, board[7].Dan);
        Assert.Equal(6, board[11].Dan);
        AssertConserved(board, scores);
    }),

    ("TC-OAQ-03 gặp ô quan thì dừng lượt, không ăn", () =>
    {
        var board = Empty();
        board[0].Quan = 1; board[6].Quan = 1;
        board[4].Dan = 1;
        var scores = NewScores();
        int gained = OAnQuanRules.ApplyMove(board, scores, 4, +1, 0);
        Assert.Equal(0, gained);
        Assert.Equal(1, board[5].Dan);
        Assert.Equal(1, board[6].Quan);
    }),

    ("TC-OAQ-04 ăn ô quan được 10 điểm", () =>
    {
        var board = Empty();
        board[0].Quan = 1;
        board[6].Quan = 1; board[6].Dan = 2;
        board[3].Dan = 1;
        var scores = NewScores();
        // Sow 3 -> 4; pit 5 empty, pit 6 holds the quan plus 2 stones.
        int gained = OAnQuanRules.ApplyMove(board, scores, 3, +1, 0);
        Assert.Equal(12, gained);
        Assert.Equal(1, scores[0].QuanCaptured);
        Assert.True(board[6].IsEmpty, "quan pit must be emptied");
    }),

    ("TC-OAQ-05 ăn liên tiếp nhiều ô (chuỗi trống-có)", () =>
    {
        var board = Empty();
        board[0].Quan = 1; board[6].Quan = 1;
        board[7].Dan = 1;
        board[10].Dan = 3;
        board[0].Dan = 4;
        var scores = NewScores();
        // Sow 7 -> 8; 9 empty, take 10 (3); 11 empty, take 0 (quan + 4).
        int gained = OAnQuanRules.ApplyMove(board, scores, 7, +1, 1);
        Assert.Equal(3 + 4 + 10, gained);
        Assert.Equal(7, scores[1].DanCaptured);
        Assert.Equal(1, scores[1].QuanCaptured);
    }),

    ("TC-OAQ-06 nước đi không hợp lệ không làm đổi bàn cờ", () =>
    {
        var board = OAnQuanRules.CreateInitialBoard();
        var scores = NewScores();
        Assert.Equal(0, OAnQuanRules.ApplyMove(board, scores, 0, +1, 0));
        Assert.Equal(0, OAnQuanRules.ApplyMove(board, scores, -1, +1, 0));
        Assert.Equal(0, OAnQuanRules.ApplyMove(board, scores, 12, +1, 0));
        board[2].Dan = 0;
        Assert.Equal(0, OAnQuanRules.ApplyMove(board, scores, 2, +1, 0));
        Assert.Equal(45, board.Sum(p => p.Dan));
        Assert.Throws<ArgumentOutOfRangeException>(() => OAnQuanRules.ApplyMove(board, scores, 3, 2, 0));
    }),

    ("TC-OAQ-07 rải lại từ quân đã ăn của mình", () =>
    {
        var board = Empty();
        board[0].Quan = 1;
        var scores = NewScores();
        scores[0].DanCaptured = 8;
        Assert.True(OAnQuanRules.TryRefillSide(board, scores, 0));
        Assert.Equal(3, scores[0].DanCaptured);
        Assert.Equal(0, scores[0].BorrowedDan);
        Assert.True(OAnQuanRules.SidePits(0).All(i => board[i].Dan == 1));
    }),

    ("TC-OAQ-08 thiếu quân thì vay đối thủ", () =>
    {
        var board = Empty();
        var scores = NewScores();
        scores[1].DanCaptured = 2;
        scores[0].DanCaptured = 10;
        Assert.True(OAnQuanRules.TryRefillSide(board, scores, 1));
        Assert.Equal(0, scores[1].DanCaptured);
        Assert.Equal(7, scores[0].DanCaptured);
        Assert.Equal(3, scores[1].BorrowedDan);
    }),

    ("TC-OAQ-09 DEF-OAQ-01 rải lại thất bại không làm mất quân", () =>
    {
        var board = Empty();
        var scores = NewScores();
        scores[0].DanCaptured = 2;
        scores[1].DanCaptured = 1;
        Assert.False(OAnQuanRules.TryRefillSide(board, scores, 0));
        Assert.Equal(2, scores[0].DanCaptured);
        Assert.Equal(1, scores[1].DanCaptured);
        Assert.Equal(0, scores[0].BorrowedDan);
    }),

    ("TC-OAQ-10 kết ván: thu dân trên bàn và trả nợ", () =>
    {
        var board = Empty();
        board[2].Dan = 4; board[9].Dan = 1;
        var scores = NewScores();
        scores[0].DanCaptured = 1; scores[0].BorrowedDan = 3;
        scores[1].DanCaptured = 20; scores[1].QuanCaptured = 1;
        OAnQuanRules.SettleEndGame(board, scores);
        Assert.Equal(2, scores[0].DanCaptured);
        Assert.Equal(0, scores[0].BorrowedDan);
        Assert.Equal(24, scores[1].DanCaptured);
        Assert.Equal(0, board.Sum(p => p.Dan));
        Assert.Equal(1, OAnQuanRules.WinnerIndex(scores));
    }),

    ("TC-OAQ-11 hòa trả về -1", () =>
    {
        var scores = NewScores();
        scores[0].DanCaptured = 10;
        scores[1].QuanCaptured = 1;
        Assert.Equal(-1, OAnQuanRules.WinnerIndex(scores));
    }),

    ("TC-OAQ-12 bảo toàn quân qua 2.000 ván ngẫu nhiên và mọi ván đều kết thúc", () =>
    {
        var random = new Random(1405);
        for (int game = 0; game < 2000; game++)
        {
            var board = OAnQuanRules.CreateInitialBoard();
            var scores = NewScores();
            int player = game % 2;
            int turns = 0;
            while (!OAnQuanRules.IsGameOver(board))
            {
                Assert.True(++turns < 1000, $"game {game} did not finish");
                if (!OAnQuanRules.TryRefillSide(board, scores, player))
                {
                    break;
                }
                var pits = OAnQuanRules.PlayablePits(board, player);
                int pit = pits[random.Next(pits.Count)];
                int steps = 0;
                OAnQuanRules.ApplyMove(board, scores, pit, random.Next(2) == 0 ? -1 : 1, player, _ =>
                {
                    Assert.True(++steps < 10_000, "move never terminated");
                });
                AssertConserved(board, scores);
                player = 1 - player;
            }
            OAnQuanRules.SettleEndGame(board, scores);
            AssertConserved(board, scores);
        }
    }),
};

int failures = 0;
foreach (var (id, body) in cases)
{
    try
    {
        body();
        Console.WriteLine($"PASS {id}");
    }
    catch (Exception ex)
    {
        failures++;
        Console.WriteLine($"FAIL {id}: {ex.Message}");
    }
}
Console.WriteLine($"Total {cases.Count} | PASS {cases.Count - failures} | FAIL {failures}");
return failures;

static PitState[] Empty() => Enumerable.Range(0, OAnQuanRules.PitCount).Select(_ => new PitState()).ToArray();

static PlayerScore[] NewScores() => new[] { new PlayerScore { Name = "P1" }, new PlayerScore { Name = "P2" } };

// Stones and quans are never created or destroyed: board + captures always equal the initial set.
static void AssertConserved(PitState[] board, PlayerScore[] scores)
{
    Assert.Equal(50, board.Sum(p => p.Dan) + scores.Sum(s => s.DanCaptured));
    Assert.Equal(2, board.Sum(p => p.Quan) + scores.Sum(s => s.QuanCaptured));
}

static class Assert
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new Exception($"expected {expected}, got {actual}");
        }
    }

    public static void True(bool condition, string message = "condition is false")
    {
        if (!condition)
        {
            throw new Exception(message);
        }
    }

    public static void False(bool condition) => True(!condition, "condition is true");

    public static void Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        throw new Exception($"expected {typeof(TException).Name}");
    }
}
