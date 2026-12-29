namespace MatchThree.Core
{
    /// <summary>Looks for a swap that would create a match.</summary>
    public sealed class MoveFinder
    {
        private readonly IMatchFinder _matchFinder;

        public MoveFinder(IMatchFinder matchFinder)
        {
            _matchFinder = matchFinder;
        }

        public bool TryFindMove(Board board, out GridPosition from, out GridPosition to)
        {
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    from = new GridPosition(x, y);

                    // Checking right and up is enough: left and down are the same swaps seen from the other cell.
                    to = from.Offset(1, 0);
                    if (board.Contains(to) && WouldMatch(board, from, to))
                        return true;

                    to = from.Offset(0, 1);
                    if (board.Contains(to) && WouldMatch(board, from, to))
                        return true;
                }
            }

            from = default;
            to = default;
            return false;
        }

        private bool WouldMatch(Board board, GridPosition a, GridPosition b)
        {
            board.Swap(a, b);
            bool hasMatch = _matchFinder.FindMatches(board).Count > 0;
            board.Swap(a, b);
            return hasMatch;
        }
    }
}
