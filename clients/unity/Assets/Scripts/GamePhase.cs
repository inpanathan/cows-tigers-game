namespace AaduPuliAttam
{
    /// <summary>
    /// Current phase of the game
    /// </summary>
    public enum GamePhase
    {
        /// <summary>
        /// Pieces are being placed on the board (tigers and goats alternate)
        /// Tigers: 3 total, Goats: 15 total
        /// Tigers cannot capture until all 3 tigers are placed
        /// </summary>
        PlacingGoats,
        
        /// <summary>
        /// All pieces placed, both sides move pieces
        /// </summary>
        Moving
    }
}

