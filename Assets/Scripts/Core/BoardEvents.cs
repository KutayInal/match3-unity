using System.Collections.Generic;

namespace MatchThree.Core
{
    /// <summary>A piece that moved down to fill a gap.</summary>
    public readonly struct PieceFall
    {
        public GridPosition From { get; }
        public GridPosition To { get; }

        public PieceFall(GridPosition from, GridPosition to)
        {
            From = from;
            To = to;
        }
    }

    /// <summary>A new piece: either dropped in from above or a rocket made by a long match.</summary>
    public readonly struct PieceSpawn
    {
        public GridPosition Position { get; }
        public Piece Piece { get; }

        public PieceSpawn(GridPosition position, Piece piece)
        {
            Position = position;
            Piece = piece;
        }
    }

    /// <summary>A rocket that went off and cleared its row or column.</summary>
    public readonly struct RocketBlast
    {
        public GridPosition Position { get; }
        public PieceSpecial Special { get; }

        public RocketBlast(GridPosition position, PieceSpecial special)
        {
            Position = position;
            Special = special;
        }
    }

    /// <summary>One clear-fall-refill round. A single swap can trigger several of these.</summary>
    public sealed class CascadeStep
    {
        public IReadOnlyCollection<GridPosition> Cleared { get; }
        public IReadOnlyList<RocketBlast> Blasts { get; }
        public IReadOnlyList<PieceSpawn> CreatedRockets { get; }
        public IReadOnlyList<PieceFall> Falls { get; }
        public IReadOnlyList<PieceSpawn> Spawns { get; }
        public int ScoreGained { get; }

        public CascadeStep(
            IReadOnlyCollection<GridPosition> cleared,
            IReadOnlyList<RocketBlast> blasts,
            IReadOnlyList<PieceSpawn> createdRockets,
            IReadOnlyList<PieceFall> falls,
            IReadOnlyList<PieceSpawn> spawns,
            int scoreGained)
        {
            Cleared = cleared;
            Blasts = blasts;
            CreatedRockets = createdRockets;
            Falls = falls;
            Spawns = spawns;
            ScoreGained = scoreGained;
        }
    }

    /// <summary>Everything the view needs to replay a turn.</summary>
    public sealed class TurnResult
    {
        private static readonly CascadeStep[] NoSteps = new CascadeStep[0];

        public static readonly TurnResult Rejected = new TurnResult(false, NoSteps, false);

        public bool IsAccepted { get; }
        public IReadOnlyList<CascadeStep> Steps { get; }
        public bool WasReshuffled { get; }

        public TurnResult(bool isAccepted, IReadOnlyList<CascadeStep> steps, bool wasReshuffled)
        {
            IsAccepted = isAccepted;
            Steps = steps;
            WasReshuffled = wasReshuffled;
        }
    }
}
