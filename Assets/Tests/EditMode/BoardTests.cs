using System.Collections.Generic;
using NUnit.Framework;

namespace MatchThree.Core.Tests
{
    public class BoardTests
    {
        [Test]
        public void Collapse_DropsPiecesAndKeepsTheirOrder()
        {
            Board board = BoardParser.Parse(
                "C..",
                "S..",
                "...",
                "D..");

            List<PieceFall> falls = board.Collapse();

            Assert.AreEqual(2, falls.Count);
            Assert.AreEqual(PieceKind.Diamond, board[new GridPosition(0, 0)].Kind);
            Assert.AreEqual(PieceKind.Square, board[new GridPosition(0, 1)].Kind);
            Assert.AreEqual(PieceKind.Circle, board[new GridPosition(0, 2)].Kind);
            Assert.AreEqual(PieceKind.None, board[new GridPosition(0, 3)].Kind);
        }

        [Test]
        public void Refill_FillsOnlyEmptyCells()
        {
            Board board = BoardParser.Parse(
                "...",
                "CSD",
                "SDC");

            List<PieceSpawn> spawns = board.Refill(new ScriptedPieceSource(PieceKind.Hexagon));

            Assert.AreEqual(3, spawns.Count);
            Assert.AreEqual(PieceKind.Hexagon, board[new GridPosition(1, 2)].Kind);
            Assert.AreEqual(PieceKind.Circle, board[new GridPosition(0, 1)].Kind);
        }
    }
}
