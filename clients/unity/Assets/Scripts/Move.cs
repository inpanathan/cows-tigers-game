namespace AaduPuliAttam
{
    /// <summary>
    /// Represents a move in the game
    /// </summary>
    public struct Move
    {
        public BoardPosition From { get; }
        public BoardPosition To { get; }
        public bool IsPlacement { get; }
        public bool IsCapture { get; }

        private Move(BoardPosition from, BoardPosition to, bool isPlacement, bool isCapture)
        {
            From = from;
            To = to;
            IsPlacement = isPlacement;
            IsCapture = isCapture;
        }

        /// <summary>
        /// Create a placement move (goat placement phase)
        /// </summary>
        public static Move Placement(BoardPosition to)
        {
            return new Move(new BoardPosition(-1), to, true, false);
        }

        /// <summary>
        /// Create a regular move
        /// </summary>
        public static Move Regular(BoardPosition from, BoardPosition to)
        {
            return new Move(from, to, false, false);
        }

        /// <summary>
        /// Create a capture move (tiger jumps over goat)
        /// </summary>
        public static Move Capture(BoardPosition from, BoardPosition to)
        {
            return new Move(from, to, false, true);
        }

        public override string ToString()
        {
            if (IsPlacement)
                return $"Place -> {To}";
            if (IsCapture)
                return $"{From} captures -> {To}";
            return $"{From} -> {To}";
        }

        public override bool Equals(object obj)
        {
            return obj is Move move &&
                   From.Equals(move.From) &&
                   To.Equals(move.To) &&
                   IsPlacement == move.IsPlacement &&
                   IsCapture == move.IsCapture;
        }

        public override int GetHashCode()
        {
            return (From.Index * 1000 + To.Index) ^ (IsPlacement ? 1 : 0) ^ (IsCapture ? 2 : 0);
        }
    }
}

