using System.Collections;
using System.Collections.Generic;
using MatchThree.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace MatchThree.Game
{
    /// <summary>Shows the board and replays what the rules decided. It never changes the rules' state.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float HintAngle = 10f;
        private const float HintSpeed = 9f;
        private const float BeamThickness = 0.35f;

        [SerializeField] private float swapDuration = 0.15f;
        [SerializeField] private float clearDuration = 0.18f;
        [SerializeField] private float fallSpeed = 12f;
        [SerializeField] private Color tileColor = new Color(1f, 1f, 1f, 0.08f);

        private readonly List<GameObject> _tiles = new List<GameObject>();
        private SpriteFactory _sprites;
        private Material _material;
        private ObjectPool<SpriteRenderer> _pool;
        private SpriteRenderer[,] _pieces;
        private int _width;
        private int _height;
        private Coroutine _hint;
        private Transform[] _hintPieces;

        private void Awake()
        {
            _sprites = new SpriteFactory();
            _material = new Material(Shader.Find("Sprites/Default"));
            _pool = new ObjectPool<SpriteRenderer>(
                () => CreateRenderer("Piece", 1),
                piece => piece.gameObject.SetActive(true),
                piece => piece.gameObject.SetActive(false));
        }

        public void Build(Board board)
        {
            HideHint();

            if (_pieces != null)
            {
                foreach (SpriteRenderer piece in _pieces)
                    _pool.Release(piece);
            }

            if (board.Width != _width || board.Height != _height)
                BuildTiles(board.Width, board.Height);

            _pieces = new SpriteRenderer[_width, _height];
            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    var position = new GridPosition(x, y);
                    _pieces[x, y] = CreatePiece(board[position], ToWorld(position));
                }
            }
        }

        public bool TryGetCell(Vector3 worldPosition, out GridPosition cell)
        {
            Vector3 local = worldPosition - ToWorld(new GridPosition(0, 0));
            cell = new GridPosition(Mathf.RoundToInt(local.x), Mathf.RoundToInt(local.y));
            return cell.X >= 0 && cell.X < _width && cell.Y >= 0 && cell.Y < _height;
        }

        public IEnumerator AnimateSwap(GridPosition a, GridPosition b)
        {
            Transform pieceA = _pieces[a.X, a.Y].transform;
            Transform pieceB = _pieces[b.X, b.Y].transform;

            for (float time = 0f; time < swapDuration; time += Time.deltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, time / swapDuration);
                pieceA.position = Vector3.Lerp(ToWorld(a), ToWorld(b), progress);
                pieceB.position = Vector3.Lerp(ToWorld(b), ToWorld(a), progress);
                yield return null;
            }

            pieceA.position = ToWorld(b);
            pieceB.position = ToWorld(a);

            SpriteRenderer temp = _pieces[a.X, a.Y];
            _pieces[a.X, a.Y] = _pieces[b.X, b.Y];
            _pieces[b.X, b.Y] = temp;
        }

        public IEnumerator AnimateStep(CascadeStep step)
        {
            yield return AnimateClear(step.Cleared, step.Blasts);

            foreach (PieceSpawn rocket in step.CreatedRockets)
                _pieces[rocket.Position.X, rocket.Position.Y] = CreatePiece(rocket.Piece, ToWorld(rocket.Position));

            yield return AnimateFalls(step.Falls, step.Spawns);
        }

        /// <summary>Rocks two pieces until HideHint is called.</summary>
        public void ShowHint(GridPosition a, GridPosition b)
        {
            HideHint();
            _hintPieces = new[] { _pieces[a.X, a.Y].transform, _pieces[b.X, b.Y].transform };
            _hint = StartCoroutine(AnimateHint());
        }

        public void HideHint()
        {
            if (_hint == null)
                return;

            StopCoroutine(_hint);
            _hint = null;
            foreach (Transform piece in _hintPieces)
                piece.rotation = Quaternion.identity;
        }

        private IEnumerator AnimateHint()
        {
            for (float time = 0f; ; time += Time.deltaTime)
            {
                Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * HintSpeed) * HintAngle);
                foreach (Transform piece in _hintPieces)
                    piece.rotation = rotation;

                yield return null;
            }
        }

        private IEnumerator AnimateClear(IReadOnlyCollection<GridPosition> cleared, IReadOnlyList<RocketBlast> blasts)
        {
            var beams = new List<SpriteRenderer>();
            foreach (RocketBlast blast in blasts)
                beams.Add(CreateBeam(blast));

            for (float time = 0f; time < clearDuration; time += Time.deltaTime)
            {
                Vector3 scale = Vector3.one * (1f - time / clearDuration);
                foreach (GridPosition cell in cleared)
                    _pieces[cell.X, cell.Y].transform.localScale = scale;

                foreach (SpriteRenderer beam in beams)
                    beam.color = new Color(1f, 1f, 1f, 0.8f * (1f - time / clearDuration));

                yield return null;
            }

            foreach (SpriteRenderer beam in beams)
                Destroy(beam.gameObject);

            foreach (GridPosition cell in cleared)
            {
                _pool.Release(_pieces[cell.X, cell.Y]);
                _pieces[cell.X, cell.Y] = null;
            }
        }

        private IEnumerator AnimateFalls(IReadOnlyList<PieceFall> falls, IReadOnlyList<PieceSpawn> spawns)
        {
            var moving = new List<(Transform piece, Vector3 target)>();

            foreach (PieceFall fall in falls)
            {
                SpriteRenderer piece = _pieces[fall.From.X, fall.From.Y];
                _pieces[fall.From.X, fall.From.Y] = null;
                _pieces[fall.To.X, fall.To.Y] = piece;
                moving.Add((piece.transform, ToWorld(fall.To)));
            }

            // New pieces wait in a stack above their column.
            var stackHeights = new int[_width];
            foreach (PieceSpawn spawn in spawns)
            {
                int column = spawn.Position.X;
                var start = new GridPosition(column, _height + stackHeights[column]++);
                SpriteRenderer piece = CreatePiece(spawn.Piece, ToWorld(start));
                _pieces[column, spawn.Position.Y] = piece;
                moving.Add((piece.transform, ToWorld(spawn.Position)));
            }

            bool isMoving = true;
            while (isMoving)
            {
                isMoving = false;
                foreach ((Transform piece, Vector3 target) in moving)
                {
                    piece.position = Vector3.MoveTowards(piece.position, target, fallSpeed * Time.deltaTime);
                    isMoving |= piece.position != target;
                }

                yield return null;
            }
        }

        private void BuildTiles(int width, int height)
        {
            foreach (GameObject tile in _tiles)
                Destroy(tile);
            _tiles.Clear();

            _width = width;
            _height = height;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    SpriteRenderer tile = CreateRenderer("Tile", 0);
                    tile.sprite = _sprites.Tile;
                    tile.color = tileColor;
                    tile.transform.position = ToWorld(new GridPosition(x, y));
                    _tiles.Add(tile.gameObject);
                }
            }
        }

        private SpriteRenderer CreatePiece(Piece data, Vector3 position)
        {
            SpriteRenderer piece = _pool.Get();
            piece.sprite = _sprites.GetPiece(data);
            piece.transform.position = position;
            piece.transform.localScale = Vector3.one;
            return piece;
        }

        private SpriteRenderer CreateBeam(RocketBlast blast)
        {
            bool isRow = blast.Special == PieceSpecial.RowRocket;
            Vector3 position = ToWorld(blast.Position);
            SpriteRenderer beam = CreateRenderer("Rocket Beam", 2);
            beam.sprite = _sprites.Tile;
            beam.transform.position = isRow
                ? new Vector3(transform.position.x, position.y, position.z)
                : new Vector3(position.x, transform.position.y, position.z);
            beam.transform.localScale = isRow
                ? new Vector3(_width, BeamThickness, 1f)
                : new Vector3(BeamThickness, _height, 1f);
            return beam;
        }

        private SpriteRenderer CreateRenderer(string objectName, int sortingOrder)
        {
            var child = new GameObject(objectName);
            child.transform.SetParent(transform);
            var spriteRenderer = child.AddComponent<SpriteRenderer>();
            spriteRenderer.sharedMaterial = _material;
            spriteRenderer.sortingOrder = sortingOrder;
            return spriteRenderer;
        }

        private Vector3 ToWorld(GridPosition cell) =>
            transform.position + new Vector3(cell.X - (_width - 1) / 2f, cell.Y - (_height - 1) / 2f, 0f);
    }
}
