using System;

namespace MatchThree.Core
{
    public sealed class RandomPieceSource : IPieceSource
    {
        private static readonly PieceKind[] Kinds =
        {
            PieceKind.Circle, PieceKind.Square, PieceKind.Diamond, PieceKind.Triangle, PieceKind.Hexagon
        };

        private readonly Random _random;

        public RandomPieceSource(int seed)
        {
            _random = new Random(seed);
        }

        public PieceKind Next() => Kinds[_random.Next(Kinds.Length)];
    }
}
