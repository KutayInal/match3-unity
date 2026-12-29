using System.Collections.Generic;
using NUnit.Framework;

namespace MatchThree.Core.Tests
{
    public class LineMatchFinderTests
    {
        private readonly LineMatchFinder _finder = new LineMatchFinder();

        [Test]
        public void FindMatches_ReturnsNothingForTwoInARow()
        {
            Board board = BoardParser.Parse(
                "CCS",
                "SDC",
                "DSC");

            Assert.AreEqual(0, _finder.FindMatches(board).Count);
        }

        [Test]
        public void FindMatches_FindsRunAtTheRightEdge()
        {
            Board board = BoardParser.Parse(
                "SCCC",
                "CSDS",
                "DDSC");

            List<Match> matches = _finder.FindMatches(board);

            Assert.AreEqual(1, matches.Count);
            Assert.IsTrue(matches[0].IsHorizontal);
            Assert.AreEqual(3, matches[0].Cells.Count);
            Assert.AreEqual(new GridPosition(1, 2), matches[0].Cells[0]);
        }

        [Test]
        public void FindMatches_FindsBothRunsInLShape()
        {
            Board board = BoardParser.Parse(
                "CSD",
                "CDS",
                "CCC");

            Assert.AreEqual(2, _finder.FindMatches(board).Count);
        }

        [Test]
        public void FindMatches_IgnoresEmptyCells()
        {
            Board board = BoardParser.Parse("...", "...", "...");

            Assert.AreEqual(0, _finder.FindMatches(board).Count);
        }
    }
}
