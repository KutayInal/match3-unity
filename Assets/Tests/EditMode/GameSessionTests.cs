using NUnit.Framework;

namespace MatchThree.Core.Tests
{
    public class GameSessionTests
    {
        private static readonly LineMatchFinder Finder = new LineMatchFinder();

        // Swapping (2, 0) with (2, 1) completes a row of circles at the bottom.
        private static Board OneMoveBoard() => BoardParser.Parse(
            "SDTH",
            "DTCS",
            "CCSD");

        [Test]
        public void TrySwap_RejectsSwapWithoutMatchAndRestoresTheBoard()
        {
            Board board = OneMoveBoard();
            var session = new GameSession(board, 5, 1000, new RandomPieceSource(1), Finder);

            TurnResult result = session.TrySwap(new GridPosition(0, 2), new GridPosition(1, 2));

            Assert.IsFalse(result.IsAccepted);
            Assert.AreEqual(5, session.MovesLeft);
            Assert.AreEqual(PieceKind.Square, board[new GridPosition(0, 2)].Kind);
        }

        [Test]
        public void TrySwap_RejectsCellsThatAreNotAdjacent()
        {
            var session = new GameSession(OneMoveBoard(), 5, 1000, new RandomPieceSource(1), Finder);

            Assert.IsFalse(session.TrySwap(new GridPosition(0, 0), new GridPosition(2, 0)).IsAccepted);
        }

        [Test]
        public void TrySwap_ScoresTheMatchAndSpendsAMove()
        {
            var source = new ScriptedPieceSource(PieceKind.Hexagon, PieceKind.Square, PieceKind.Diamond);
            var session = new GameSession(OneMoveBoard(), 5, 1000, source, Finder);

            TurnResult result = session.TrySwap(new GridPosition(2, 0), new GridPosition(2, 1));

            Assert.IsTrue(result.IsAccepted);
            Assert.AreEqual(1, result.Steps.Count);
            Assert.AreEqual(3, result.Steps[0].Cleared.Count);
            Assert.AreEqual(30, session.Score);
            Assert.AreEqual(4, session.MovesLeft);
        }

        [Test]
        public void TrySwap_MultipliesScoreForTheSecondCascade()
        {
            // The first three spawns form a row of hexagons at the top, which clears as a second cascade.
            var source = new ScriptedPieceSource(
                PieceKind.Hexagon, PieceKind.Hexagon, PieceKind.Hexagon,
                PieceKind.Circle, PieceKind.Square, PieceKind.Circle);
            Board board = BoardParser.Parse(
                "SDTS",
                "DTCS",
                "CCSD");
            var session = new GameSession(board, 5, 1000, source, Finder);

            TurnResult result = session.TrySwap(new GridPosition(2, 0), new GridPosition(2, 1));

            Assert.AreEqual(2, result.Steps.Count);
            Assert.AreEqual(30, result.Steps[0].ScoreGained);
            Assert.AreEqual(60, result.Steps[1].ScoreGained);
            Assert.AreEqual(90, session.Score);
        }

        [Test]
        public void State_IsWonWhenTheTargetIsReachedOnTheLastMove()
        {
            var session = new GameSession(OneMoveBoard(), 1, 30, new RandomPieceSource(1), Finder);

            session.TrySwap(new GridPosition(2, 0), new GridPosition(2, 1));

            Assert.AreEqual(GameState.Won, session.State);
        }

        [Test]
        public void State_IsLostWhenMovesRunOut()
        {
            var session = new GameSession(OneMoveBoard(), 1, 100000, new RandomPieceSource(1), Finder);

            session.TrySwap(new GridPosition(2, 0), new GridPosition(2, 1));

            Assert.AreEqual(GameState.Lost, session.State);
            Assert.IsFalse(session.TrySwap(new GridPosition(0, 0), new GridPosition(1, 0)).IsAccepted);
        }

        [Test]
        public void NewBoards_HaveNoMatchesAndAlwaysHaveAMove()
        {
            var moveFinder = new MoveFinder(Finder);

            for (int seed = 0; seed < 200; seed++)
            {
                var session = new GameSession(8, 8, 20, 1500, new RandomPieceSource(seed), Finder);

                Assert.AreEqual(0, Finder.FindMatches(session.Board).Count, $"Seed {seed}");
                Assert.IsTrue(moveFinder.TryFindMove(session.Board, out _, out _), $"Seed {seed}");
            }
        }

        [Test]
        public void EveryTurn_LeavesAFullBoardWithoutMatches()
        {
            var moveFinder = new MoveFinder(Finder);

            for (int seed = 0; seed < 50; seed++)
            {
                var session = new GameSession(8, 8, 20, int.MaxValue, new RandomPieceSource(seed), Finder);

                while (session.State == GameState.Playing)
                {
                    Assert.IsTrue(moveFinder.TryFindMove(session.Board, out GridPosition from, out GridPosition to));
                    Assert.IsTrue(session.TrySwap(from, to).IsAccepted);
                    Assert.AreEqual(0, Finder.FindMatches(session.Board).Count);

                    for (int x = 0; x < 8; x++)
                        for (int y = 0; y < 8; y++)
                            Assert.AreNotEqual(PieceKind.None, session.Board[new GridPosition(x, y)].Kind);
                }
            }
        }
    }
}
