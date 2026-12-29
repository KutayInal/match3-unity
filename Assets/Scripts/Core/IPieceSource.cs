namespace MatchThree.Core
{
    /// <summary>Decides which piece appears next. Tests replace it with a scripted source.</summary>
    public interface IPieceSource
    {
        PieceKind Next();
    }
}
