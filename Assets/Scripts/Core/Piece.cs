namespace MatchThree.Core
{
    public enum PieceSpecial
    {
        None = 0,
        RowRocket,
        ColumnRocket
    }

    /// <summary>What a cell holds: a kind, which decides matching, and an optional special power.</summary>
    public readonly struct Piece
    {
        public static readonly Piece Empty = default;

        public PieceKind Kind { get; }
        public PieceSpecial Special { get; }
        public bool IsEmpty => Kind == PieceKind.None;

        public Piece(PieceKind kind, PieceSpecial special = PieceSpecial.None)
        {
            Kind = kind;
            Special = special;
        }
    }
}
