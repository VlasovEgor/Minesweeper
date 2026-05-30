namespace Saper.Model
{
    public enum CellRevealResult
    {
        None = 0,
        Revealed = 1,
        MineHit = 2,
        AlreadyRevealed = 3,
        Flagged = 4,
        OutOfBounds = 5
    }
}
