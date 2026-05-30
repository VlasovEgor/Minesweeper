namespace Saper.Model
{
    public sealed class CellData
    {
        public int X { get; }
        public int Y { get; }

        public bool HasMine { get; private set; }
        public int NeighborMineCount { get; private set; }
        public bool IsRevealed { get; private set; }
        public bool IsFlagged { get; private set; }

        public CellData(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void SetMine(bool hasMine)
        {
            HasMine = hasMine;
        }

        public void SetNeighborMineCount(int count)
        {
            NeighborMineCount = count;
        }

        public void Reveal()
        {
            IsRevealed = true;
        }

        public void SetFlagged(bool isFlagged)
        {
            IsFlagged = isFlagged;
        }
    }
}
