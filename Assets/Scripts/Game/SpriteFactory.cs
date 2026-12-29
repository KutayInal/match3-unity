using System;
using System.Collections.Generic;
using MatchThree.Core;
using UnityEngine;

namespace MatchThree.Game
{
    /// <summary>Draws the piece sprites in code, so the project needs no art files.</summary>
    public sealed class SpriteFactory
    {
        private const int TextureSize = 128;

        private readonly Dictionary<(PieceKind, PieceSpecial), Sprite> _pieces =
            new Dictionary<(PieceKind, PieceSpecial), Sprite>();

        public Sprite Tile { get; }

        public SpriteFactory()
        {
            Tile = Draw(Color.white, p => Polygon(p, 4, 45f, 0.47f), PieceSpecial.None);
            AddPiece(PieceKind.Circle, p => p.magnitude - 0.39f);
            AddPiece(PieceKind.Square, p => Polygon(p, 4, 45f, 0.34f));
            AddPiece(PieceKind.Diamond, p => Polygon(p, 4, 0f, 0.31f));
            AddPiece(PieceKind.Triangle, p => Polygon(p + new Vector2(0f, 0.09f), 3, 90f, 0.25f));
            AddPiece(PieceKind.Hexagon, p => Polygon(p, 6, 0f, 0.36f));
        }

        public Sprite GetPiece(Piece piece) => _pieces[(piece.Kind, piece.Special)];

        private void AddPiece(PieceKind kind, Func<Vector2, float> distanceToEdge)
        {
            foreach (PieceSpecial special in new[] { PieceSpecial.None, PieceSpecial.RowRocket, PieceSpecial.ColumnRocket })
                _pieces[(kind, special)] = Draw(GetColor(kind), distanceToEdge, special);
        }

        private static Color GetColor(PieceKind kind)
        {
            switch (kind)
            {
                case PieceKind.Circle: return new Color(0.93f, 0.34f, 0.36f);
                case PieceKind.Square: return new Color(0.27f, 0.60f, 0.95f);
                case PieceKind.Diamond: return new Color(0.98f, 0.78f, 0.25f);
                case PieceKind.Triangle: return new Color(0.35f, 0.80f, 0.49f);
                case PieceKind.Hexagon: return new Color(0.70f, 0.47f, 0.93f);
                default: return Color.clear;
            }
        }

        /// <summary>Distance to the edge of a regular polygon: negative inside, positive outside.</summary>
        private static float Polygon(Vector2 point, int sides, float cornerAngle, float inradius)
        {
            float distance = float.MinValue;
            for (int i = 0; i < sides; i++)
            {
                float angle = (cornerAngle + (i + 0.5f) * 360f / sides) * Mathf.Deg2Rad;
                var edgeNormal = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                distance = Mathf.Max(distance, Vector2.Dot(point, edgeNormal) - inradius);
            }

            return distance;
        }

        /// <summary>Distance to a double-headed arrow that shows which way the rocket fires.</summary>
        private static float RocketArrow(Vector2 point, PieceSpecial special)
        {
            if (special == PieceSpecial.None)
                return float.MaxValue;

            bool isRow = special == PieceSpecial.RowRocket;
            float along = Mathf.Abs(isRow ? point.x : point.y);
            float across = Mathf.Abs(isRow ? point.y : point.x);

            float shaft = Mathf.Max(along - 0.13f, across - 0.035f);
            float head = Mathf.Max(0.11f - along, (along + across - 0.23f) * 0.7f);
            return Mathf.Min(shaft, head);
        }

        private static Sprite Draw(Color color, Func<Vector2, float> distanceToEdge, PieceSpecial special)
        {
            var pixels = new Color[TextureSize * TextureSize];
            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    var point = new Vector2((x + 0.5f) / TextureSize - 0.5f, (y + 0.5f) / TextureSize - 0.5f);

                    // Fading over about one pixel gives smooth edges.
                    float arrow = Mathf.Clamp01(0.5f - RocketArrow(point, special) * TextureSize);
                    Color pixel = Color.Lerp(color, Color.white, arrow);
                    pixel.a = Mathf.Clamp01(0.5f - distanceToEdge(point) * TextureSize);
                    pixels[y * TextureSize + x] = pixel;
                }
            }

            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(
                texture, new Rect(0f, 0f, TextureSize, TextureSize), new Vector2(0.5f, 0.5f), TextureSize);
        }
    }
}
