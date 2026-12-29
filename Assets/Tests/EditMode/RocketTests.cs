using NUnit.Framework;

namespace MatchThree.Core.Tests
{
    public class RocketTests
    {
        private static readonly LineMatchFinder Finder = new LineMatchFinder();

        // Swapping (2, 0) with (2, 1) makes a row of four circles at the bottom.
        private static Board FourInARowBoard() => BoardParser.Parse(
            "SDTHS",
            "DTHSD",
            "HSCDT",
            "CCSCH");

        private static CascadeStep PlayFirstStep(Board board)
        {
            var session = new GameSession(board, 5, 100000, new RandomPieceSource(1), Finder);
            return session.TrySwap(new GridPosition(2, 0), new GridPosition(2, 1)).Steps[0];
        }

        [Test]
        public void MatchOfFour_CreatesARocketWhereThePlayerSwapped()
        {
            CascadeStep step = PlayFirstStep(FourInARowBoard());

            Assert.AreEqual(4, step.Cleared.Count);
            Assert.AreEqual(1, step.CreatedRockets.Count);
            Assert.AreEqual(new GridPosition(2, 0), step.CreatedRockets[0].Position);
            Assert.AreEqual(PieceSpecial.RowRocket, step.CreatedRockets[0].Piece.Special);
            Assert.AreEqual(PieceKind.Circle, step.CreatedRockets[0].Piece.Kind);
        }

        [Test]
        public void MatchOfThree_CreatesNoRocket()
        {
            Board board = FourInARowBoard();
            board[new GridPosition(3, 0)] = new Piece(PieceKind.Diamond);

            Assert.AreEqual(0, PlayFirstStep(board).CreatedRockets.Count);
        }

        [Test]
        public void RowRocket_ClearsItsWholeRow()
        {
            Board board = FourInARowBoard();
            board[new GridPosition(3, 0)] = new Piece(PieceKind.Diamond);
            board[new GridPosition(0, 0)] = new Piece(PieceKind.Circle, PieceSpecial.RowRocket);

            CascadeStep step = PlayFirstStep(board);

            Assert.AreEqual(1, step.Blasts.Count);
            Assert.AreEqual(5, step.Cleared.Count);
            Assert.AreEqual(50, step.ScoreGained);
        }

        [Test]
        public void Rocket_SetsOffAnotherRocketInItsPath()
        {
            Board board = FourInARowBoard();
            board[new GridPosition(3, 0)] = new Piece(PieceKind.Diamond);
            board[new GridPosition(0, 0)] = new Piece(PieceKind.Circle, PieceSpecial.RowRocket);
            board[new GridPosition(4, 0)] = new Piece(PieceKind.Hexagon, PieceSpecial.ColumnRocket);

            CascadeStep step = PlayFirstStep(board);

            // Five cells in the row and three more in the last column.
            Assert.AreEqual(2, step.Blasts.Count);
            Assert.AreEqual(8, step.Cleared.Count);
        }
    }
}
