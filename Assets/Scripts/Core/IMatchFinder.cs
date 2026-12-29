using System.Collections.Generic;

namespace MatchThree.Core
{
    public interface IMatchFinder
    {
        /// <summary>Returns every match on the board. Crossing matches are listed separately and share a cell.</summary>
        List<Match> FindMatches(Board board);
    }
}
