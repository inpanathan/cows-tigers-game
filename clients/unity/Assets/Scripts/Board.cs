using System.Collections.Generic;
using System.Linq;

namespace AaduPuliAttam
{
    /// <summary>
    /// Traditional Aadu Puli Attam board
    /// 4 horizontal lines + 6 slanted straight lines
    /// NO other connections
    /// </summary>
    public class Board
    {
        public const int TotalPositions = 23;
        public const int TotalTigers = 3;
        public const int TotalGoats = 15;
        public const int GoatsToWin = 5;

        public static readonly BoardPosition[] TigerStartPositions = new[]
        {
            new BoardPosition(0),
            new BoardPosition(1),
            new BoardPosition(2)
        };

        // ONLY the specified connections:
        // Horizontal: 1-2-3-4-5-6, 7-8-9-10-11-12, 13-14-15-16-17-18, 19-20-21-22
        // Slanted: 1-7-13, 0-2-8-14-19, 0-3-9-15-20, 0-4-10-16-21, 0-5-11-17-22, 6-12-18
        
        private static readonly Dictionary<int, int[]> AdjacencyList = new Dictionary<int, int[]>
        {
            // Position 0 (apex) - connects to 4 slanted lines
            { 0, new[] { 2, 3, 4, 5 } },
            
            // Row 1 (positions 1-6)
            { 1, new[] { 2, 7 } },                    // Horizontal to 2, slanted to 7
            { 2, new[] { 0, 1, 3, 8 } },              // Apex, horizontal both sides, slanted to 8
            { 3, new[] { 0, 2, 4, 9 } },              // Apex, horizontal both sides, slanted to 9
            { 4, new[] { 0, 3, 5, 10 } },             // Apex, horizontal both sides, slanted to 10
            { 5, new[] { 0, 4, 6, 11 } },             // Apex, horizontal both sides, slanted to 11
            { 6, new[] { 5, 12 } },                   // Horizontal to 5, slanted to 12
            
            // Row 2 (positions 7-12)
            { 7, new[] { 1, 8, 13 } },                // Slanted from 1, horizontal to 8, slanted to 13
            { 8, new[] { 2, 7, 9, 14 } },             // Slanted from 2, horizontal both sides, slanted to 14
            { 9, new[] { 3, 8, 10, 15 } },            // Slanted from 3, horizontal both sides, slanted to 15
            { 10, new[] { 4, 9, 11, 16 } },           // Slanted from 4, horizontal both sides, slanted to 16
            { 11, new[] { 5, 10, 12, 17 } },          // Slanted from 5, horizontal both sides, slanted to 17
            { 12, new[] { 6, 11, 18 } },              // Slanted from 6, horizontal to 11, slanted to 18
            
            // Row 3 (positions 13-18)
            { 13, new[] { 7, 14 } },                  // Slanted from 7, horizontal to 14
            { 14, new[] { 8, 13, 15, 19 } },          // Slanted from 8, horizontal both sides, slanted to 19
            { 15, new[] { 9, 14, 16, 20 } },          // Slanted from 9, horizontal both sides, slanted to 20
            { 16, new[] { 10, 15, 17, 21 } },         // Slanted from 10, horizontal both sides, slanted to 21
            { 17, new[] { 11, 16, 18, 22 } },         // Slanted from 11, horizontal both sides, slanted to 22
            { 18, new[] { 12, 17 } },                 // Slanted from 12, horizontal to 17
            
            // Row 4 (positions 19-22)
            { 19, new[] { 14, 20 } },                 // Slanted from 14, horizontal to 20
            { 20, new[] { 15, 19, 21 } },             // Slanted from 15, horizontal both sides
            { 21, new[] { 16, 20, 22 } },             // Slanted from 16, horizontal both sides
            { 22, new[] { 17, 21 } }                  // Slanted from 17, horizontal to 21
        };
        
        // Valid jump paths for captures
        private static readonly Dictionary<(int, int), int> ValidJumps = new Dictionary<(int, int), int>
        {
            // Horizontal line 1: 1-2-3-4-5-6
            {(1, 3), 2}, {(3, 1), 2},
            {(2, 4), 3}, {(4, 2), 3},
            {(3, 5), 4}, {(5, 3), 4},
            {(4, 6), 5}, {(6, 4), 5},
            
            // Horizontal line 2: 7-8-9-10-11-12
            {(7, 9), 8}, {(9, 7), 8},
            {(8, 10), 9}, {(10, 8), 9},
            {(9, 11), 10}, {(11, 9), 10},
            {(10, 12), 11}, {(12, 10), 11},
            
            // Horizontal line 3: 13-14-15-16-17-18
            {(13, 15), 14}, {(15, 13), 14},
            {(14, 16), 15}, {(16, 14), 15},
            {(15, 17), 16}, {(17, 15), 16},
            {(16, 18), 17}, {(18, 16), 17},
            
            // Horizontal line 4: 19-20-21-22
            {(19, 21), 20}, {(21, 19), 20},
            {(20, 22), 21}, {(22, 20), 21},
            
            // Slanted line 1: 1-7-13
            {(1, 13), 7}, {(13, 1), 7},
            
            // Slanted line 2: 0-2-8-14-19
            {(0, 8), 2}, {(8, 0), 2},
            {(2, 14), 8}, {(14, 2), 8},
            {(8, 19), 14}, {(19, 8), 14},
            {(0, 14), 8}, {(14, 0), 8},  // Long jump
            {(2, 19), 14}, {(19, 2), 14}, // Long jump
            
            // Slanted line 3: 0-3-9-15-20
            {(0, 9), 3}, {(9, 0), 3},
            {(3, 15), 9}, {(15, 3), 9},
            {(9, 20), 15}, {(20, 9), 15},
            {(0, 15), 9}, {(15, 0), 9},  // Long jump
            {(3, 20), 15}, {(20, 3), 15}, // Long jump
            
            // Slanted line 4: 0-4-10-16-21
            {(0, 10), 4}, {(10, 0), 4},
            {(4, 16), 10}, {(16, 4), 10},
            {(10, 21), 16}, {(21, 10), 16},
            {(0, 16), 10}, {(16, 0), 10},  // Long jump
            {(4, 21), 16}, {(21, 4), 16}, // Long jump
            
            // Slanted line 5: 0-5-11-17-22
            {(0, 11), 5}, {(11, 0), 5},
            {(5, 17), 11}, {(17, 5), 11},
            {(11, 22), 17}, {(22, 11), 17},
            {(0, 17), 11}, {(17, 0), 11},  // Long jump
            {(5, 22), 17}, {(22, 5), 17}, // Long jump
            
            // Slanted line 6: 6-12-18
            {(6, 18), 12}, {(18, 6), 12}
        };

        private readonly PieceType[] positions;

        public Board()
        {
            positions = new PieceType[TotalPositions];
        }

        public Board(Board other)
        {
            positions = new PieceType[TotalPositions];
            System.Array.Copy(other.positions, positions, TotalPositions);
        }

        public PieceType GetPieceAt(BoardPosition pos)
        {
            if (pos.Index < 0 || pos.Index >= TotalPositions)
                return PieceType.None;
            return positions[pos.Index];
        }

        public void SetPieceAt(BoardPosition pos, PieceType piece)
        {
            if (pos.Index >= 0 && pos.Index < TotalPositions)
            {
                positions[pos.Index] = piece;
            }
        }

        public bool IsEmpty(BoardPosition pos)
        {
            return GetPieceAt(pos) == PieceType.None;
        }

        public IEnumerable<BoardPosition> GetAdjacentPositions(BoardPosition pos)
        {
            if (AdjacencyList.TryGetValue(pos.Index, out int[] adjacents))
            {
                return adjacents.Select(i => new BoardPosition(i));
            }
            return Enumerable.Empty<BoardPosition>();
        }

        public bool AreAdjacent(BoardPosition from, BoardPosition to)
        {
            return GetAdjacentPositions(from).Contains(to);
        }

        public BoardPosition? GetMiddlePosition(BoardPosition from, BoardPosition to)
        {
            if (ValidJumps.TryGetValue((from.Index, to.Index), out int middleIndex))
            {
                return new BoardPosition(middleIndex);
            }
            return null;
        }

        public int CountPieces(PieceType pieceType)
        {
            int count = 0;
            for (int i = 0; i < TotalPositions; i++)
            {
                if (positions[i] == pieceType)
                    count++;
            }
            return count;
        }

        public IEnumerable<BoardPosition> GetPositionsWithPiece(PieceType pieceType)
        {
            for (int i = 0; i < TotalPositions; i++)
            {
                if (positions[i] == pieceType)
                {
                    yield return new BoardPosition(i);
                }
            }
        }

        public void InitializeStartingPosition()
        {
            for (int i = 0; i < TotalPositions; i++)
            {
                positions[i] = PieceType.None;
            }
        }

        public Board Clone()
        {
            return new Board(this);
        }
    }
}
