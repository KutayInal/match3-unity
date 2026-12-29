using System;
using System.Collections.Generic;

namespace MatchThree.Core
{
    /// <summary>Holds the pieces and applies basic operations. It knows nothing about matches or score.</summary>
    public sealed class Board
    {
        private readonly Piece[,] _cells;

        public int Width { get; }
        public int Height { get; }

        public Board(int width, int height)
        {
            if (width < 3 || height < 3)
                throw new ArgumentException("The board must be at least 3x3.");

            Width = width;
            Height = height;
            _cells = new Piece[width, height];
        }

        public Piece this[GridPosition position]
        {
            get => _cells[position.X, position.Y];
            set => _cells[position.X, position.Y] = value;
        }

        public bool Contains(GridPosition position) =>
            position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;

        public void Swap(GridPosition a, GridPosition b)
        {
            Piece temp = this[a];
            this[a] = this[b];
            this[b] = temp;
        }

        /// <summary>Drops pieces into the empty cells below them and returns every move made.</summary>
        public List<PieceFall> Collapse()
        {
            var falls = new List<PieceFall>();

            for (int x = 0; x < Width; x++)
            {
                int nextFreeY = 0;
                for (int y = 0; y < Height; y++)
                {
                    if (_cells[x, y].IsEmpty)
                        continue;

                    if (y != nextFreeY)
                    {
                        _cells[x, nextFreeY] = _cells[x, y];
                        _cells[x, y] = Piece.Empty;
                        falls.Add(new PieceFall(new GridPosition(x, y), new GridPosition(x, nextFreeY)));
                    }

                    nextFreeY++;
                }
            }

            return falls;
        }

        /// <summary>Fills every empty cell from the source and returns the new pieces.</summary>
        public List<PieceSpawn> Refill(IPieceSource source)
        {
            var spawns = new List<PieceSpawn>();

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (!_cells[x, y].IsEmpty)
                        continue;

                    _cells[x, y] = new Piece(source.Next());
                    spawns.Add(new PieceSpawn(new GridPosition(x, y), _cells[x, y]));
                }
            }

            return spawns;
        }
    }
}
