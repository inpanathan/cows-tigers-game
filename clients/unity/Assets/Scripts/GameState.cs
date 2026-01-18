using System.Collections.Generic;
using System.Linq;

namespace AaduPuliAttam
{
    /// <summary>
    /// Represents the complete state of the game
    /// </summary>
    public class GameState
    {
        public Board Board { get; set; }
        public Player CurrentPlayer { get; set; }
        public GamePhase Phase { get; set; }
        public int TigersPlaced { get; set; }
        public int GoatsPlaced { get; set; }
        public int GoatsCaptured { get; set; }
        public Player? Winner { get; set; }
        public bool IsGameOver { get; set; }

        public GameState()
        {
            Board = new Board();
            Board.InitializeStartingPosition();
            CurrentPlayer = Player.Tiger; // Will be set by game controller based on user choice
            Phase = GamePhase.PlacingGoats; // Start with placing phase (both tigers and goats)
            TigersPlaced = 0;
            GoatsPlaced = 0;
            GoatsCaptured = 0;
            Winner = null;
            IsGameOver = false;
        }

        /// <summary>
        /// Copy constructor
        /// </summary>
        public GameState(GameState other)
        {
            Board = other.Board.Clone();
            CurrentPlayer = other.CurrentPlayer;
            Phase = other.Phase;
            TigersPlaced = other.TigersPlaced;
            GoatsPlaced = other.GoatsPlaced;
            GoatsCaptured = other.GoatsCaptured;
            Winner = other.Winner;
            IsGameOver = other.IsGameOver;
        }

        /// <summary>
        /// Get all legal moves for the current player
        /// </summary>
        public List<Move> GetLegalMoves()
        {
            if (IsGameOver)
                return new List<Move>();

            var moves = new List<Move>();

            if (Phase == GamePhase.PlacingGoats)
            {
                // During placement phase
                if (CurrentPlayer == Player.Tiger && TigersPlaced < 3)
                {
                    // Tiger can place if hasn't placed all 3 yet
                    for (int i = 0; i < Board.TotalPositions; i++)
                    {
                        var pos = new BoardPosition(i);
                        if (Board.IsEmpty(pos))
                        {
                            moves.Add(Move.Placement(pos));
                        }
                    }
                }
                else if (CurrentPlayer == Player.Goat && GoatsPlaced < Board.TotalGoats)
                {
                    // Goat can place if hasn't placed all 15 yet
                    for (int i = 0; i < Board.TotalPositions; i++)
                    {
                        var pos = new BoardPosition(i);
                        if (Board.IsEmpty(pos))
                        {
                            moves.Add(Move.Placement(pos));
                        }
                    }
                }
                else if (CurrentPlayer == Player.Tiger && TigersPlaced >= 3)
                {
                    // Tiger has placed all 3, can now move existing tigers
                    var tigerPieces = Board.GetPositionsWithPiece(PieceType.Tiger);
                    foreach (var from in tigerPieces)
                    {
                        // Regular moves to adjacent empty positions
                        foreach (var to in Board.GetAdjacentPositions(from))
                        {
                            if (Board.IsEmpty(to))
                            {
                                moves.Add(Move.Regular(from, to));
                            }
                        }

                        // Tiger CAN capture during placement, but ONLY after all 3 tigers are placed
                        foreach (var adjacent in Board.GetAdjacentPositions(from))
                        {
                            if (Board.GetPieceAt(adjacent) == PieceType.Goat)
                            {
                                foreach (var landing in Board.GetAdjacentPositions(adjacent))
                                {
                                    if (Board.IsEmpty(landing) && landing != from)
                                    {
                                        var middleCheck = Board.GetMiddlePosition(from, landing);
                                        if (middleCheck.HasValue && middleCheck.Value == adjacent)
                                        {
                                            moves.Add(Move.Capture(from, landing));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                // Movement phase
                var pieceType = CurrentPlayer == Player.Tiger ? PieceType.Tiger : PieceType.Goat;
                var pieces = Board.GetPositionsWithPiece(pieceType);

                foreach (var from in pieces)
                {
                    // Regular moves to adjacent empty positions
                    foreach (var to in Board.GetAdjacentPositions(from))
                    {
                        if (Board.IsEmpty(to))
                        {
                            moves.Add(Move.Regular(from, to));
                        }
                    }

                    // Tiger capture moves
                    if (CurrentPlayer == Player.Tiger)
                    {
                        foreach (var adjacent in Board.GetAdjacentPositions(from))
                        {
                            if (Board.GetPieceAt(adjacent) == PieceType.Goat)
                            {
                                // Check if we can jump over the goat
                                var middle = adjacent;
                                foreach (var landing in Board.GetAdjacentPositions(middle))
                                {
                                    if (Board.IsEmpty(landing) && landing != from)
                                    {
                                        // Verify this is a valid jump (from-middle-landing are in line)
                                        var middleCheck = Board.GetMiddlePosition(from, landing);
                                        if (middleCheck.HasValue && middleCheck.Value == middle)
                                        {
                                            moves.Add(Move.Capture(from, landing));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return moves;
        }

        /// <summary>
        /// Check if a move is legal
        /// </summary>
        public bool IsLegalMove(Move move)
        {
            return GetLegalMoves().Contains(move);
        }

        /// <summary>
        /// Apply a move to the game state
        /// </summary>
        public bool ApplyMove(Move move)
        {
            if (!IsLegalMove(move))
                return false;

            if (move.IsPlacement)
            {
                if (CurrentPlayer == Player.Tiger)
                {
                    // Place tiger
                    Board.SetPieceAt(move.To, PieceType.Tiger);
                    TigersPlaced++;
                    UnityEngine.Debug.Log($"Tiger placed! Count: {TigersPlaced}/3");
                }
                else if (CurrentPlayer == Player.Goat)
                {
                    // Place goat
                    Board.SetPieceAt(move.To, PieceType.Goat);
                    GoatsPlaced++;
                    UnityEngine.Debug.Log($"Goat placed! Count: {GoatsPlaced}/15");
                }
                
                // Check if all pieces are placed
                if (TigersPlaced >= 3 && GoatsPlaced >= Board.TotalGoats)
                {
                    Phase = GamePhase.Moving;
                    UnityEngine.Debug.Log("All pieces placed! Moving to Moving phase");
                }
            }
            else if (move.IsCapture)
            {
                // Tiger captures goat
                var middle = Board.GetMiddlePosition(move.From, move.To);
                if (middle.HasValue && Board.GetPieceAt(middle.Value) == PieceType.Goat)
                {
                    Board.SetPieceAt(middle.Value, PieceType.None);
                    GoatsCaptured++;
                }
                Board.SetPieceAt(move.To, Board.GetPieceAt(move.From));
                Board.SetPieceAt(move.From, PieceType.None);
            }
            else
            {
                // Regular move
                Board.SetPieceAt(move.To, Board.GetPieceAt(move.From));
                Board.SetPieceAt(move.From, PieceType.None);
            }

            // Check win conditions BEFORE switching players
            CheckWinConditions();

            // Switch player
            CurrentPlayer = CurrentPlayer == Player.Tiger ? Player.Goat : Player.Tiger;
            
            // If the next player has no legal moves, handle it
            if (!IsGameOver && GetLegalMoves().Count == 0)
            {
                HandleNoLegalMoves();
            }

            return true;
        }

        /// <summary>
        /// Check if the game has been won
        /// </summary>
        private void CheckWinConditions()
        {
            // Tiger wins if they captured enough goats
            if (GoatsCaptured >= Board.GoatsToWin)
            {
                Winner = Player.Tiger;
                IsGameOver = true;
                return;
            }

            // Check if tigers are completely blocked (Goat wins)
            // This check needs to look at tigers after a Goat move
            if (Phase == GamePhase.Moving)
            {
                // If goat just moved, check if tigers are blocked
                if (CurrentPlayer == Player.Goat)
                {
                    // Temporarily check tiger moves
                    var tigerPieces = Board.GetPositionsWithPiece(PieceType.Tiger);
                    bool tigerHasMoves = false;
                    
                    foreach (var from in tigerPieces)
                    {
                        // Check for regular moves
                        foreach (var to in Board.GetAdjacentPositions(from))
                        {
                            if (Board.IsEmpty(to))
                            {
                                tigerHasMoves = true;
                                break;
                            }
                        }
                        
                        if (!tigerHasMoves)
                        {
                            // Check for capture moves
                            foreach (var adjacent in Board.GetAdjacentPositions(from))
                            {
                                if (Board.GetPieceAt(adjacent) == PieceType.Goat)
                                {
                                    // Check if we can jump over the goat
                                    foreach (var landing in Board.GetAdjacentPositions(adjacent))
                                    {
                                        if (Board.IsEmpty(landing) && landing != from)
                                        {
                                            // Verify this is a valid jump (from-middle-landing are in line)
                                            var middleCheck = Board.GetMiddlePosition(from, landing);
                                            if (middleCheck.HasValue && middleCheck.Value == adjacent)
                                            {
                                                tigerHasMoves = true;
                                                break;
                                            }
                                        }
                                    }
                                    if (tigerHasMoves) break;
                                }
                            }
                        }
                        
                        if (tigerHasMoves) break;
                    }
                    
                    if (!tigerHasMoves)
                    {
                        Winner = Player.Goat;
                        IsGameOver = true;
                        return;
                    }
                }
            }
        }
        
        /// <summary>
        /// Handle the case when a player has no legal moves
        /// </summary>
        private void HandleNoLegalMoves()
        {
            if (Phase == GamePhase.Moving && CurrentPlayer == Player.Tiger)
            {
                // Tiger has no moves in moving phase = Goat wins
                Winner = Player.Goat;
                IsGameOver = true;
            }
            else if (Phase == GamePhase.PlacingGoats && CurrentPlayer == Player.Tiger)
            {
                // Tiger has no moves during placement phase = skip their turn
                // This is rare but can happen with many goats placed
                CurrentPlayer = Player.Goat;
            }
            // Goat should always have legal moves during placement (unless board is full)
            // Goat having no moves during moving phase is valid (game continues)
        }

        /// <summary>
        /// Create a copy of this game state
        /// </summary>
        public GameState Clone()
        {
            return new GameState(this);
        }

        /// <summary>
        /// Get a simple string representation of the game state
        /// </summary>
        public override string ToString()
        {
            return $"Phase: {Phase}, Player: {CurrentPlayer}, Goats: {GoatsPlaced}/{Board.TotalGoats}, Captured: {GoatsCaptured}, GameOver: {IsGameOver}";
        }
    }
}

