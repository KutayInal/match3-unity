using System;

namespace MatchThree.Core
{
    /// <summary>A cell on the board. (0, 0) is the bottom-left corner.</summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public int X { get; }
        public int Y { get; }

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        public GridPosition Offset(int dx, int dy) => new GridPosition(X + dx, Y + dy);

        public bool IsAdjacentTo(GridPosition other) =>
            Math.Abs(X - other.X) + Math.Abs(Y - other.Y) == 1;

        public bool Equals(GridPosition other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => $"({X}, {Y})";
    }
}
