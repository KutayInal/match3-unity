using System;
using System.Collections;
using MatchThree.Core;
using UnityEngine;

namespace MatchThree.Game
{
    /// <summary>Connects player input, the rules (GameSession) and the views.</summary>
    [RequireComponent(typeof(BoardView), typeof(HudView))]
    public sealed class GameController : MonoBehaviour
    {
        private const float SwipeThreshold = 0.4f;

        [SerializeField] private LevelData[] levels;
        [SerializeField, Min(1f)] private float hintDelay = 5f;

        private BoardView _boardView;
        private HudView _hud;
        private Camera _camera;
        private GameSession _session;
        private GridPosition? _pressedCell;
        private Vector3 _pressedPoint;
        private bool _isAnimating;
        private int _levelIndex;
        private float _idleTime;
        private bool _isHintVisible;

        private LevelData CurrentLevel => levels[_levelIndex];

        private void Awake()
        {
            _boardView = GetComponent<BoardView>();
            _hud = GetComponent<HudView>();
            _camera = Camera.main;
        }

        private void Start()
        {
            if (levels == null || levels.Length == 0)
            {
                Debug.LogError("GameController has no levels. Add LevelData assets to its Levels list.", this);
                enabled = false;
                return;
            }

            _camera.transform.position = transform.position + new Vector3(0f, 0f, -10f);
            _camera.transform.rotation = Quaternion.identity;
            _camera.orthographic = true;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0.11f, 0.13f, 0.22f);
            StartLevel();
        }

        private void Update()
        {
            FitCamera();

            if (_isAnimating)
                return;

            if (_session.State != GameState.Playing)
            {
                if (PointerInput.WasPressed)
                    StartNextLevel();
                return;
            }

            UpdateHint();
            ReadSwipe();
        }

        private void StartNextLevel()
        {
            // A lost level is played again. After the last level the game returns to the first.
            if (_session.State == GameState.Won)
                _levelIndex = (_levelIndex + 1) % levels.Length;

            StartLevel();
        }

        private void StartLevel()
        {
            LevelData level = CurrentLevel;
            _session = new GameSession(
                level.Width, level.Height, level.Moves, level.TargetScore,
                new RandomPieceSource(Environment.TickCount), new LineMatchFinder());
            _pressedCell = null;
            ResetHint();
            _boardView.Build(_session.Board);
            ShowHud(0, GameState.Playing);
        }

        private void ShowHud(int score, GameState state) =>
            _hud.Show(_levelIndex + 1, score, _session.TargetScore, _session.MovesLeft, state);

        private void UpdateHint()
        {
            if (PointerInput.WasPressed || PointerInput.IsHeld)
            {
                ResetHint();
                return;
            }

            _idleTime += Time.deltaTime;
            if (_isHintVisible || _idleTime < hintDelay)
                return;

            if (_session.TryFindHint(out GridPosition from, out GridPosition to))
            {
                _boardView.ShowHint(from, to);
                _isHintVisible = true;
            }
        }

        private void ResetHint()
        {
            _idleTime = 0f;
            _isHintVisible = false;
            _boardView.HideHint();
        }

        private void ReadSwipe()
        {
            Vector3 point = _camera.ScreenToWorldPoint(PointerInput.ScreenPosition);

            if (PointerInput.WasPressed)
            {
                _pressedCell = _boardView.TryGetCell(point, out GridPosition cell) ? cell : (GridPosition?)null;
                _pressedPoint = point;
                return;
            }

            if (_pressedCell == null)
                return;

            if (!PointerInput.IsHeld)
            {
                _pressedCell = null;
                return;
            }

            Vector3 drag = point - _pressedPoint;
            bool isHorizontal = Mathf.Abs(drag.x) > Mathf.Abs(drag.y);
            if (Mathf.Abs(isHorizontal ? drag.x : drag.y) < SwipeThreshold)
                return;

            GridPosition from = _pressedCell.Value;
            GridPosition to = isHorizontal
                ? from.Offset(drag.x > 0f ? 1 : -1, 0)
                : from.Offset(0, drag.y > 0f ? 1 : -1);
            _pressedCell = null;

            if (_session.Board.Contains(to))
                StartCoroutine(PlayTurn(from, to));
        }

        private IEnumerator PlayTurn(GridPosition from, GridPosition to)
        {
            _isAnimating = true;
            ResetHint();

            int shownScore = _session.Score;
            TurnResult result = _session.TrySwap(from, to);

            yield return _boardView.AnimateSwap(from, to);

            if (result.IsAccepted)
            {
                ShowHud(shownScore, GameState.Playing);

                foreach (CascadeStep step in result.Steps)
                {
                    shownScore += step.ScoreGained;
                    ShowHud(shownScore, GameState.Playing);
                    yield return _boardView.AnimateStep(step);
                }

                if (result.WasReshuffled)
                    _boardView.Build(_session.Board);

                ShowHud(_session.Score, _session.State);
            }
            else
            {
                yield return _boardView.AnimateSwap(from, to);
            }

            _isAnimating = false;
        }

        private void FitCamera()
        {
            // Leaves room for the score above the board and the message below it.
            float sizeForHeight = (CurrentLevel.Height + 4f) / 2f;
            float sizeForWidth = (CurrentLevel.Width + 0.6f) / 2f / _camera.aspect;
            _camera.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);
        }
    }
}
