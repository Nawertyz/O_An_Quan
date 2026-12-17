using System;
using System.Collections.Generic;
using System.Linq;

namespace AI.Engine
{
    /// <summary>Contents of one pit: small stones (dân) and the mandarin piece (quan).</summary>
    public sealed class PitState
    {
        public int Dan { get; set; }
        public int Quan { get; set; }

        public bool IsEmpty => Dan == 0 && Quan == 0;
        public bool HasAny => Dan > 0 || Quan > 0;
    }

    /// <summary>Captured pieces of one player. A captured quan is worth 10 points.</summary>
    public sealed class PlayerScore
    {
        public const int QuanValue = 10;

        public string Name { get; set; } = string.Empty;
        public int DanCaptured { get; set; }
        public int QuanCaptured { get; set; }

        /// <summary>Stones borrowed from the opponent to refill an empty side; repaid at game end.</summary>
        public int BorrowedDan { get; set; }

        public int TotalPoints => DanCaptured + (QuanCaptured * QuanValue);
    }

    /// <summary>Kind of board change reported while a move is applied, so the UI can animate it.</summary>
    public enum MoveStepKind
    {
        Sow,
        PickUp,
        Capture
    }

    /// <summary>
    /// Pure rules of Ô Ăn Quan, independent of WinForms so they can be unit tested and
    /// shared by the real move (animated) and the AI look-ahead (silent).
    /// Board layout: pits 0 and 6 are quan pits, 1..5 belong to player 0, 7..11 to player 1.
    /// </summary>
    public static class OAnQuanRules
    {
        public const int PitCount = 12;
        public const int StonesPerPit = 5;
        public const int PitsPerSide = 5;

        public static bool IsQuanPit(int pitIndex) => pitIndex == 0 || pitIndex == 6;

        public static int Normalize(int index)
        {
            int mod = index % PitCount;
            return mod < 0 ? mod + PitCount : mod;
        }

        public static int[] SidePits(int playerIndex) =>
            playerIndex == 0 ? new[] { 1, 2, 3, 4, 5 } : new[] { 7, 8, 9, 10, 11 };

        public static bool IsOwnPit(int playerIndex, int pitIndex) => SidePits(playerIndex).Contains(pitIndex);

        public static PitState[] CreateInitialBoard()
        {
            var board = new PitState[PitCount];
            for (int i = 0; i < PitCount; i++)
            {
                board[i] = new PitState { Dan = IsQuanPit(i) ? 0 : StonesPerPit, Quan = IsQuanPit(i) ? 1 : 0 };
            }
            return board;
        }

        public static PitState[] Clone(PitState[] board) =>
            board.Select(p => new PitState { Dan = p.Dan, Quan = p.Quan }).ToArray();

        public static PlayerScore[] Clone(PlayerScore[] scores) =>
            scores.Select(s => new PlayerScore
            {
                Name = s.Name,
                DanCaptured = s.DanCaptured,
                QuanCaptured = s.QuanCaptured,
                BorrowedDan = s.BorrowedDan
            }).ToArray();

        public static List<int> PlayablePits(PitState[] board, int playerIndex) =>
            SidePits(playerIndex).Where(i => board[i].Dan > 0).ToList();

        public static bool IsSideEmpty(PitState[] board, int playerIndex) =>
            SidePits(playerIndex).All(i => board[i].Dan == 0);

        /// <summary>The game ends when both quan pits are completely empty.</summary>
        public static bool IsGameOver(PitState[] board) => board[0].IsEmpty && board[6].IsEmpty;

        /// <summary>
        /// Plays one move: sow the chosen pit, keep sowing from the next pit while it holds stones,
        /// then capture across each "empty pit followed by a non-empty pit" pair.
        /// The turn stops when the next pit is a quan pit.
        /// </summary>
        /// <param name="direction">+1 or -1 in board index order.</param>
        /// <param name="onStep">Optional callback after each visible change (used for animation and sound).</param>
        /// <returns>Points gained by <paramref name="actingPlayer"/>; 0 when the move is not legal.</returns>
        public static int ApplyMove(PitState[] board, PlayerScore[] scores, int pitIndex, int direction, int actingPlayer, Action<MoveStepKind> onStep = null)
        {
            if (pitIndex < 0 || pitIndex >= PitCount || IsQuanPit(pitIndex) || board[pitIndex].Dan <= 0)
            {
                return 0;
            }
            if (direction != 1 && direction != -1)
            {
                throw new ArgumentOutOfRangeException(nameof(direction), "Direction must be +1 or -1.");
            }

            PlayerScore score = scores[actingPlayer];
            int pointsBefore = score.TotalPoints;
            int stones = board[pitIndex].Dan;
            board[pitIndex].Dan = 0;
            int current = pitIndex;
            onStep?.Invoke(MoveStepKind.PickUp);

            while (true)
            {
                while (stones > 0)
                {
                    current = Normalize(current + direction);
                    board[current].Dan++;
                    stones--;
                    onStep?.Invoke(MoveStepKind.Sow);
                }

                int nextPit = Normalize(current + direction);
                if (IsQuanPit(nextPit))
                {
                    break;
                }

                if (board[nextPit].Dan > 0)
                {
                    stones = board[nextPit].Dan;
                    board[nextPit].Dan = 0;
                    current = nextPit;
                    onStep?.Invoke(MoveStepKind.PickUp);
                    continue;
                }

                // Capture chain: every empty pit followed by an occupied pit earns that pit.
                int capturePit = Normalize(nextPit + direction);
                while (board[nextPit].IsEmpty && board[capturePit].HasAny)
                {
                    score.DanCaptured += board[capturePit].Dan;
                    score.QuanCaptured += board[capturePit].Quan;
                    board[capturePit].Dan = 0;
                    board[capturePit].Quan = 0;
                    onStep?.Invoke(MoveStepKind.Capture);
                    nextPit = Normalize(capturePit + direction);
                    capturePit = Normalize(nextPit + direction);
                }
                break;
            }

            return score.TotalPoints - pointsBefore;
        }

        /// <summary>
        /// Refills an empty side with one stone per pit, first from the player's own captures,
        /// then by borrowing from the opponent. Scores change only when the refill succeeds,
        /// so a failed refill never loses stones.
        /// </summary>
        /// <returns>True when the side has stones to play (already or after refilling).</returns>
        public static bool TryRefillSide(PitState[] board, PlayerScore[] scores, int playerIndex)
        {
            if (!IsSideEmpty(board, playerIndex))
            {
                return true;
            }

            int otherPlayer = 1 - playerIndex;
            int needed = PitsPerSide;
            int own = Math.Min(needed, scores[playerIndex].DanCaptured);
            int borrowed = Math.Min(needed - own, scores[otherPlayer].DanCaptured);
            if (own + borrowed < needed)
            {
                return false;
            }

            scores[playerIndex].DanCaptured -= own;
            scores[otherPlayer].DanCaptured -= borrowed;
            scores[playerIndex].BorrowedDan += borrowed;
            foreach (int pit in SidePits(playerIndex))
            {
                board[pit].Dan = 1;
            }
            return true;
        }

        /// <summary>
        /// Final settlement: stones left on each side go to that side's owner, then borrowed stones
        /// are repaid as far as the borrower's captures allow.
        /// </summary>
        public static void SettleEndGame(PitState[] board, PlayerScore[] scores)
        {
            for (int player = 0; player < 2; player++)
            {
                foreach (int pit in SidePits(player))
                {
                    scores[player].DanCaptured += board[pit].Dan;
                    board[pit].Dan = 0;
                }
            }

            for (int player = 0; player < 2; player++)
            {
                PlayerScore debtor = scores[player];
                int paidBack = Math.Min(debtor.BorrowedDan, debtor.DanCaptured);
                debtor.DanCaptured -= paidBack;
                debtor.BorrowedDan -= paidBack;
                scores[1 - player].DanCaptured += paidBack;
            }
        }

        /// <summary>Index of the winner, or -1 for a draw.</summary>
        public static int WinnerIndex(PlayerScore[] scores)
        {
            int diff = scores[0].TotalPoints - scores[1].TotalPoints;
            return diff == 0 ? -1 : (diff > 0 ? 0 : 1);
        }
    }
}
