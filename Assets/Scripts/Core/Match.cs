using System.Collections.Generic;

namespace MatchThree.Core
{
    /// <summary>A straight run of three or more pieces of the same kind.</summary>
    public sealed class Match
    {
        public PieceKind Kind { get; }
        public bool IsHorizontal { get; }
        public IReadOnlyList<GridPosition> Cells { get; }

        public Match(PieceKind kind, bool isHorizontal, IReadOnlyList<GridPosition> cells)
        {
            Kind = kind;
            IsHorizontal = isHorizontal;
            Cells = cells;
        }
    }
}
