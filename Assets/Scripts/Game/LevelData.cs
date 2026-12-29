using UnityEngine;

namespace MatchThree.Game
{
    /// <summary>Settings of one level. New levels are added as assets, without changing code.</summary>
    [CreateAssetMenu(fileName = "Level", menuName = "Match-3/Level")]
    public sealed class LevelData : ScriptableObject
    {
        [SerializeField, Range(4, 10)] private int width = 8;
        [SerializeField, Range(4, 10)] private int height = 8;
        [SerializeField, Min(1)] private int moves = 20;
        [SerializeField, Min(1)] private int targetScore = 1500;

        public int Width => width;
        public int Height => height;
        public int Moves => moves;
        public int TargetScore => targetScore;
    }
}
