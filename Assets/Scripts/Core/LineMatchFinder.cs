using System.Collections.Generic;

namespace MatchThree.Core
{
    /// <summary>Finds horizontal and vertical runs of three or more equal pieces.</summary>
    public sealed class LineMatchFinder : IMatchFinder
    {
        private const int MinimumRunLength = 3;

        public List<Match> FindMatches(Board board)
        {
            var matches = new List<Match>();

            for (int y = 0; y < board.Height; y++)
                CollectRuns(board, new GridPosition(0, y), true, board.Width, matches);

            for (int x = 0; x < board.Width; x++)
                CollectRuns(board, new GridPosition(x, 0), false, board.Height, matches);

            return matches;
        }

        private static void CollectRuns(
            Board board, GridPosition start, bool isHorizontal, int length, List<Match> matches)
        {
            int dx = isHorizontal ? 1 : 0;
            int dy = isHorizontal ? 0 : 1;
            int runStart = 0;

            for (int i = 1; i <= length; i++)
            {
                PieceKind runKind = board[start.Offset(dx * runStart, dy * runStart)].Kind;
                bool runContinues = i < length && board[start.Offset(dx * i, dy * i)].Kind == runKind;
                if (runContinues)
                    continue;

                if (runKind != PieceKind.None && i - runStart >= MinimumRunLength)
                {
                    var cells = new List<GridPosition>();
                    for (int j = runStart; j < i; j++)
                        cells.Add(start.Offset(dx * j, dy * j));

                    matches.Add(new Match(runKind, isHorizontal, cells));
                }

                runStart = i;
            }
        }
    }
}
