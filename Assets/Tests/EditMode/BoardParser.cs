using System;
using System.Collections.Generic;

namespace MatchThree.Core.Tests
{
    /// <summary>Builds boards from text so each test shows its board. The first row is the top row.</summary>
    internal static class BoardParser
    {
        public static Board Parse(params string[] rows)
        {
            var board = new Board(rows[0].Length, rows.Length);
            for (int row = 0; row < rows.Length; row++)
            {
                for (int x = 0; x < board.Width; x++)
                    board[new GridPosition(x, rows.Length - 1 - row)] = new Piece(ToKind(rows[row][x]));
            }

            return board;
        }

        private static PieceKind ToKind(char symbol)
        {
            switch (symbol)
            {
                case '.': return PieceKind.None;
                case 'C': return PieceKind.Circle;
                case 'S': return PieceKind.Square;
                case 'D': return PieceKind.Diamond;
                case 'T': return PieceKind.Triangle;
                case 'H': return PieceKind.Hexagon;
                default: throw new ArgumentException($"Unknown symbol '{symbol}'.");
            }
        }
    }

    /// <summary>Returns the given pieces in order, then starts again.</summary>
    internal sealed class ScriptedPieceSource : IPieceSource
    {
        private readonly PieceKind[] _pieces;
        private int _next;

        public ScriptedPieceSource(params PieceKind[] pieces)
        {
            _pieces = pieces;
        }

        public PieceKind Next() => _pieces[_next++ % _pieces.Length];
    }
}
