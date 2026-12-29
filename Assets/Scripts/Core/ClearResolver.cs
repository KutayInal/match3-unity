using System.Collections.Generic;

namespace MatchThree.Core
{
    /// <summary>Turns matches into cleared cells: sets off rockets and creates new ones from long matches.</summary>
    public sealed class ClearResolver
    {
        private const int RocketMatchLength = 4;

        public HashSet<GridPosition> Clear(
            Board board,
            List<Match> matches,
            IReadOnlyList<GridPosition> swappedCells,
            List<RocketBlast> blasts,
            List<PieceSpawn> createdRockets)
        {
            var cleared = new HashSet<GridPosition>();
            var pending = new Queue<GridPosition>();

            foreach (Match match in matches)
            {
                foreach (GridPosition cell in match.Cells)
                    AddOnce(cell, cleared, pending);
            }

            // A rocket can hit another rocket, so cells are processed until no new ones are added.
            while (pending.Count > 0)
            {
                GridPosition position = pending.Dequeue();
                PieceSpecial special = board[position].Special;
                if (special == PieceSpecial.None)
                    continue;

                blasts.Add(new RocketBlast(position, special));
                if (special == PieceSpecial.RowRocket)
                {
                    for (int x = 0; x < board.Width; x++)
                        AddOnce(new GridPosition(x, position.Y), cleared, pending);
                }
                else
                {
                    for (int y = 0; y < board.Height; y++)
                        AddOnce(new GridPosition(position.X, y), cleared, pending);
                }
            }

            foreach (GridPosition position in cleared)
                board[position] = Piece.Empty;

            // New rockets are placed last, so a blast in the same step cannot remove them.
            CreateRockets(board, matches, swappedCells, createdRockets);
            return cleared;
        }

        private static void CreateRockets(
            Board board, List<Match> matches, IReadOnlyList<GridPosition> swappedCells, List<PieceSpawn> createdRockets)
        {
            foreach (Match match in matches)
            {
                if (match.Cells.Count < RocketMatchLength)
                    continue;

                GridPosition position = ChooseRocketCell(match, swappedCells);
                if (!board[position].IsEmpty)
                    continue;

                var rocket = new Piece(
                    match.Kind, match.IsHorizontal ? PieceSpecial.RowRocket : PieceSpecial.ColumnRocket);
                board[position] = rocket;
                createdRockets.Add(new PieceSpawn(position, rocket));
            }
        }

        /// <summary>The rocket appears where the player moved a piece, or mid-run when a cascade made the match.</summary>
        private static GridPosition ChooseRocketCell(Match match, IReadOnlyList<GridPosition> swappedCells)
        {
            foreach (GridPosition cell in match.Cells)
            {
                foreach (GridPosition swapped in swappedCells)
                {
                    if (cell.Equals(swapped))
                        return cell;
                }
            }

            return match.Cells[match.Cells.Count / 2];
        }

        private static void AddOnce(GridPosition position, HashSet<GridPosition> cleared, Queue<GridPosition> pending)
        {
            if (cleared.Add(position))
                pending.Enqueue(position);
        }
    }
}
