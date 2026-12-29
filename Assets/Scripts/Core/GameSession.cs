using System;
using System.Collections.Generic;

namespace MatchThree.Core
{
    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    /// <summary>The rules of the game: valid swaps, cascades, score, moves, winning and losing.</summary>
    public sealed class GameSession
    {
        private const int PointsPerPiece = 10;
        private const int MaxGenerationAttempts = 1000;

        private readonly IPieceSource _pieceSource;
        private readonly IMatchFinder _matchFinder;
        private readonly MoveFinder _moveFinder;
        private readonly ClearResolver _clearResolver = new ClearResolver();

        public Board Board { get; }
        public int TargetScore { get; }
        public int Score { get; private set; }
        public int MovesLeft { get; private set; }

        public GameState State
        {
            get
            {
                if (Score >= TargetScore) return GameState.Won;
                return MovesLeft > 0 ? GameState.Playing : GameState.Lost;
            }
        }

        /// <summary>Starts a level on a new board with no ready-made matches and at least one move.</summary>
        public GameSession(int width, int height, int moves, int targetScore, IPieceSource pieceSource, IMatchFinder matchFinder)
            : this(new Board(width, height), moves, targetScore, pieceSource, matchFinder)
        {
            GeneratePlayableBoard();
        }

        /// <summary>Starts a level on a prepared board.</summary>
        public GameSession(Board board, int moves, int targetScore, IPieceSource pieceSource, IMatchFinder matchFinder)
        {
            Board = board ?? throw new ArgumentNullException(nameof(board));
            _pieceSource = pieceSource ?? throw new ArgumentNullException(nameof(pieceSource));
            _matchFinder = matchFinder ?? throw new ArgumentNullException(nameof(matchFinder));
            _moveFinder = new MoveFinder(matchFinder);
            MovesLeft = moves;
            TargetScore = targetScore;
        }

        public TurnResult TrySwap(GridPosition a, GridPosition b)
        {
            if (State != GameState.Playing || !Board.Contains(a) || !Board.Contains(b) || !a.IsAdjacentTo(b))
                return TurnResult.Rejected;

            Board.Swap(a, b);
            if (_matchFinder.FindMatches(Board).Count == 0)
            {
                Board.Swap(a, b);
                return TurnResult.Rejected;
            }

            MovesLeft--;
            List<CascadeStep> steps = ResolveCascades(a, b);

            bool needsReshuffle = State == GameState.Playing && !_moveFinder.TryFindMove(Board, out _, out _);
            if (needsReshuffle)
                GeneratePlayableBoard();

            return new TurnResult(true, steps, needsReshuffle);
        }

        /// <summary>Finds a valid move to show as a hint.</summary>
        public bool TryFindHint(out GridPosition from, out GridPosition to) =>
            _moveFinder.TryFindMove(Board, out from, out to);

        private List<CascadeStep> ResolveCascades(params GridPosition[] swappedCells)
        {
            var steps = new List<CascadeStep>();
            List<Match> matches = _matchFinder.FindMatches(Board);

            while (matches.Count > 0)
            {
                var blasts = new List<RocketBlast>();
                var rockets = new List<PieceSpawn>();
                HashSet<GridPosition> cleared = _clearResolver.Clear(Board, matches, swappedCells, blasts, rockets);

                // Each following cascade is worth more: x1, x2, x3...
                int multiplier = steps.Count + 1;
                int gained = cleared.Count * PointsPerPiece * multiplier;
                Score += gained;

                List<PieceFall> falls = Board.Collapse();
                List<PieceSpawn> spawns = Board.Refill(_pieceSource);
                steps.Add(new CascadeStep(cleared, blasts, rockets, falls, spawns, gained));

                // The player's swap only decides rocket positions in the first round.
                swappedCells = Array.Empty<GridPosition>();
                matches = _matchFinder.FindMatches(Board);
            }

            return steps;
        }

        private void GeneratePlayableBoard()
        {
            for (int attempt = 0; attempt < MaxGenerationAttempts; attempt++)
            {
                FillWithoutMatches();
                if (_moveFinder.TryFindMove(Board, out _, out _))
                    return;
            }

            throw new InvalidOperationException("Could not generate a board with a possible move.");
        }

        private void FillWithoutMatches()
        {
            for (int x = 0; x < Board.Width; x++)
            {
                for (int y = 0; y < Board.Height; y++)
                {
                    var position = new GridPosition(x, y);
                    int attempts = 0;
                    do
                    {
                        if (attempts++ > MaxGenerationAttempts)
                            throw new InvalidOperationException("The piece source cannot fill the board without matches.");

                        // Rockets on the board stay in place when it is reshuffled.
                        Board[position] = new Piece(_pieceSource.Next(), Board[position].Special);
                    }
                    while (CompletesRun(position, -1, 0) || CompletesRun(position, 0, -1));
                }
            }
        }

        private bool CompletesRun(GridPosition position, int dx, int dy)
        {
            GridPosition first = position.Offset(dx, dy);
            GridPosition second = position.Offset(2 * dx, 2 * dy);
            return Board.Contains(second)
                && Board[first].Kind == Board[position].Kind
                && Board[second].Kind == Board[position].Kind;
        }
    }
}
