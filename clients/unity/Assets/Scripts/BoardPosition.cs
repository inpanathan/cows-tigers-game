namespace AaduPuliAttam
{
    /// <summary>
    /// Represents a position on the Aadu Puli Attam board (0-22)
    /// </summary>
    public struct BoardPosition
    {
        public int Index { get; }

        public BoardPosition(int index)
        {
            Index = index;
        }

        public override bool Equals(object obj)
        {
            return obj is BoardPosition position && Index == position.Index;
        }

        public override int GetHashCode()
        {
            return Index;
        }

        public static bool operator ==(BoardPosition left, BoardPosition right)
        {
            return left.Index == right.Index;
        }

        public static bool operator !=(BoardPosition left, BoardPosition right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"Pos{Index}";
        }
    }
}

