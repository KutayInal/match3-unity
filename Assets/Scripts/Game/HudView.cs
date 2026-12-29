using MatchThree.Core;
using UnityEngine;

namespace MatchThree.Game
{
    /// <summary>Shows score, moves and the end-of-level message.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private int _levelNumber;
        private int _score;
        private int _targetScore;
        private int _movesLeft;
        private GameState _state;

        public void Show(int levelNumber, int score, int targetScore, int movesLeft, GameState state)
        {
            _levelNumber = levelNumber;
            _score = score;
            _targetScore = targetScore;
            _movesLeft = movesLeft;
            _state = state;
        }

        private void OnGUI()
        {
            int fontSize = Mathf.Min(Screen.height / 24, Screen.width / 18);
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.white;

            float rowHeight = fontSize * 1.6f;
            float halfWidth = Screen.width / 2f;
            GUI.Label(new Rect(0f, rowHeight * 0.1f, Screen.width, rowHeight), $"Level {_levelNumber}", style);
            GUI.Label(new Rect(0f, rowHeight * 1.1f, halfWidth, rowHeight), $"Score {_score} / {_targetScore}", style);
            GUI.Label(new Rect(halfWidth, rowHeight * 1.1f, halfWidth, rowHeight), $"Moves {_movesLeft}", style);

            if (_state == GameState.Playing)
                return;

            string message = _state == GameState.Won
                ? "Level complete!  Tap to continue"
                : "Out of moves  Tap to try again";
            var bottomRow = new Rect(0f, Screen.height - rowHeight * 1.3f, Screen.width, rowHeight);
            GUI.Label(bottomRow, message, style);
        }
    }
}
