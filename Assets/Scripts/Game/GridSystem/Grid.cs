using Game.Tiles;
using UnityEngine;

namespace Game.GridSystem
{
    public class Grid
    {
        public Tile[,] GameGrid {get; private set;}
        public int Width {get; private set;}
        public int Height {get; private set;}

        public Vector2Int CurrentPosition {get; private set;}
        public Vector2Int TargetPosition {get; private set;}

        public Grid(int width, int height)
        {
            Width = width;
            Height = height;
            GameGrid = new Tile[width, height];
        }

        public Vector2Int SetCurrentPosition(Vector2Int value) => CurrentPosition = value;
        public Vector2Int SetTargetPosition(Vector2Int value) => TargetPosition = value;
    }
}