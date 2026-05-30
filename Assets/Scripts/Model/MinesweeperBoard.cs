using System;
using System.Collections.Generic;

namespace Saper.Model
{
    public sealed class MinesweeperBoard
    {
        private readonly Random _random = new Random();

        private CellData[,] _cells;
        private CellData[] _cellList;

        private int _revealedSafeCells;
        private int _minesCount;

        public int Width { get; private set; }
        public int Height { get; private set; }

        public bool HasStarted { get; private set; }
        public bool HasWon => _revealedSafeCells == Width * Height - _minesCount;

        public IReadOnlyList<CellData> Cells => _cellList;

        public MinesweeperBoard(int width, int height, int minesCount)
        {
            NewGame(width, height, minesCount);
        }

        public void Reset()
        {
            NewGame(Width, Height, _minesCount);
        }

        private void NewGame(int width, int height, int minesCount)
        {
            ValidateSettings(width, height, minesCount);

            Width = width;
            Height = height;
            _minesCount = minesCount;
            HasStarted = false;
            _revealedSafeCells = 0;

            _cells = new CellData[Width, Height];
            _cellList = new CellData[Width * Height];

            int index = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    CellData cell = new CellData(x, y);
                    _cells[x, y] = cell;
                    _cellList[index] = cell;
                    index++;
                }
            }
        }

        public CellData GetCell(int x, int y)
        {
            return IsInBounds(x, y) ? _cells[x, y] : null;
        }

        public CellRevealResult RevealCell(int x, int y)
        {
            if (!IsInBounds(x, y))
                return CellRevealResult.OutOfBounds;

            CellData cell = _cells[x, y];

            if (cell.IsFlagged)
                return CellRevealResult.Flagged;

            if (cell.IsRevealed)
                return CellRevealResult.AlreadyRevealed;

            if (!HasStarted)
                PlaceMines(x, y);

            if (cell.HasMine)
            {
                cell.Reveal();
                return CellRevealResult.MineHit;
            }

            RevealSafeArea(cell);
            return CellRevealResult.Revealed;
        }

        public bool ToggleFlag(int x, int y)
        {
            if (!IsInBounds(x, y))
                return false;

            CellData cell = _cells[x, y];

            if (cell.IsRevealed)
                return false;

            cell.SetFlagged(!cell.IsFlagged);
            return true;
        }

        public void RevealAllMines()
        {
            foreach (CellData cell in _cellList)
            {
                if (cell.HasMine)
                    cell.Reveal();
            }
        }

        private void ValidateSettings(int width, int height, int minesCount)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive.");

            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive.");

            if (minesCount < 0)
                throw new ArgumentOutOfRangeException(nameof(minesCount), "Mines count cannot be negative.");

            long totalCells = (long)width * height;

            if (totalCells > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(width), "Board is too large.");

            if (minesCount >= totalCells)
                throw new ArgumentOutOfRangeException(nameof(minesCount), "Mines count must be less than total cells.");
        }

        private bool IsInBounds(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        private void PlaceMines(int safeX, int safeY)
        {
            List<CellData> candidates = new List<CellData>(_cellList.Length - 1);

            foreach (CellData cell in _cellList)
            {
                if (cell.X == safeX && cell.Y == safeY)
                    continue;

                candidates.Add(cell);
            }

            for (int i = 0; i < _minesCount; i++)
            {
                int randomIndex = _random.Next(i, candidates.Count);
                CellData selected = candidates[randomIndex];
                candidates[randomIndex] = candidates[i];
                candidates[i] = selected;
                selected.SetMine(true);
            }

            CalculateNeighborMineCounts();
            HasStarted = true;
        }

        private void CalculateNeighborMineCounts()
        {
            foreach (CellData cell in _cellList)
            {
                int count = 0;

                foreach (CellData neighbor in GetNeighbors(cell.X, cell.Y))
                {
                    if (neighbor.HasMine)
                        count++;
                }

                cell.SetNeighborMineCount(count);
            }
        }

        private void RevealSafeArea(CellData startCell)
        {
            RevealSafeCell(startCell);

            if (startCell.NeighborMineCount != 0)
                return;

            Queue<CellData> queue = new Queue<CellData>();
            queue.Enqueue(startCell);

            while (queue.Count > 0)
            {
                CellData current = queue.Dequeue();

                foreach (CellData neighbor in GetNeighbors(current.X, current.Y))
                {
                    if (neighbor.HasMine || neighbor.IsFlagged || neighbor.IsRevealed)
                        continue;

                    RevealSafeCell(neighbor);

                    if (neighbor.NeighborMineCount == 0)
                        queue.Enqueue(neighbor);
                }
            }
        }

        private void RevealSafeCell(CellData cell)
        {
            if (cell.IsRevealed || cell.HasMine)
                return;

            cell.Reveal();
            _revealedSafeCells++;
        }

        private IEnumerable<CellData> GetNeighbors(int x, int y)
        {
            for (int offsetY = -1; offsetY <= 1; offsetY++)
            {
                for (int offsetX = -1; offsetX <= 1; offsetX++)
                {
                    if (offsetX == 0 && offsetY == 0)
                        continue;

                    int neighborX = x + offsetX;
                    int neighborY = y + offsetY;

                    if (IsInBounds(neighborX, neighborY))
                        yield return _cells[neighborX, neighborY];
                }
            }
        }
    }
}
