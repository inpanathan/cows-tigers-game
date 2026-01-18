using System.Collections.Generic;
using System.Linq;

namespace AaduPuliAttam.AI
{
    /// <summary>
    /// AI player using minimax with alpha-beta pruning
    /// Supports three difficulty levels: Easy, Medium, Hard
    /// </summary>
    public class GameAI
    {
        private readonly int maxDepth;
        private readonly Player aiPlayer;
        private readonly DifficultyLevel difficulty;
        private int nodesEvaluated;
        private System.DateTime searchStartTime;
        private const int MaxThinkingTimeSeconds = 10; // Maximum 10 seconds per move
        
        // Opening book for Hard mode (strong first moves)
        // Expanded with more variations for strategic diversity
        private static readonly Dictionary<string, int[]> OpeningBook = new Dictionary<string, int[]>
        {
            // Tiger openings: prefer center and strong positions
            {"tiger_opening_1", new[] { 14, 15, 16 }},     // Center line control
            {"tiger_opening_2", new[] { 9, 10, 15 }},      // Controlling center diagonal
            {"tiger_opening_3", new[] { 8, 15, 17 }},      // Spread formation
            {"tiger_opening_4", new[] { 14, 16, 10 }},     // Central triangle
            
            // Goat openings: block center and limit tiger mobility
            {"goat_opening_1", new[] { 8, 9, 10, 11 }},    // Horizontal wall top
            {"goat_opening_2", new[] { 13, 14, 15, 16 }},  // Horizontal wall middle
            {"goat_opening_3", new[] { 9, 15, 11, 16 }},   // Diamond formation
            {"goat_opening_4", new[] { 14, 15, 8, 11 }},   // Center + edges
            {"goat_opening_5", new[] { 2, 8, 14, 19 }}     // Diagonal block
        };

        public GameAI(Player player, DifficultyLevel difficultyLevel)
        {
            aiPlayer = player;
            difficulty = difficultyLevel;
            
            // Set search depth based on difficulty
            maxDepth = difficulty switch
            {
                DifficultyLevel.Easy => 2,      // Very shallow search - beginner friendly
                DifficultyLevel.Medium => 4,    // Moderate search - good challenge (reduced from 7)
                DifficultyLevel.Hard => 6,      // Deep search - EXPERT level (reduced from 14 for speed)
                _ => 4
            };
        }

        /// <summary>
        /// Get the best move for the current player
        /// </summary>
        public Move GetBestMove(GameState state)
        {
            nodesEvaluated = 0;
            searchStartTime = System.DateTime.Now;
            
            var moves = state.GetLegalMoves();
            if (moves.Count == 0)
                return Move.Regular(new BoardPosition(0), new BoardPosition(0));
            
            if (moves.Count == 1)
                return moves[0];

            // Check opening book for Hard mode
            if (difficulty == DifficultyLevel.Hard)
            {
                var bookMove = GetOpeningBookMove(state);
                if (bookMove.HasValue)
                {
                    foreach (var move in moves)
                    {
                        if (move.IsPlacement && move.To.Index == bookMove.Value)
                            return move;
                    }
                }
            }

            // Order moves for better pruning (Medium and Hard)
            if (difficulty != DifficultyLevel.Easy)
            {
                moves = OrderMoves(moves, state);
            }

            Move bestMove = moves[0];
            float bestScore = float.NegativeInfinity;

            // For Hard mode, use iterative deepening
            if (difficulty == DifficultyLevel.Hard)
            {
                return GetBestMoveIterativeDeepening(state, moves);
            }

            foreach (var move in moves)
            {
                var newState = state.Clone();
                newState.ApplyMove(move);
                
                float score = -Minimax(newState, maxDepth - 1, float.NegativeInfinity, float.PositiveInfinity, false);
                
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }

            return bestMove;
        }

        /// <summary>
        /// Iterative deepening for Hard mode (search progressively deeper)
        /// </summary>
        private Move GetBestMoveIterativeDeepening(GameState state, List<Move> moves)
        {
            Move bestMove = moves[0];
            
            // Search from depth 1 up to maxDepth
            for (int depth = 1; depth <= maxDepth; depth++)
            {
                float bestScore = float.NegativeInfinity;
                
                foreach (var move in moves)
                {
                    var newState = state.Clone();
                    newState.ApplyMove(move);
                    
                    float score = -Minimax(newState, depth - 1, float.NegativeInfinity, float.PositiveInfinity, false);
                    
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMove = move;
                    }
                }
                
                // Re-order moves based on this iteration's results for next iteration
                moves = OrderMoves(moves, state);
            }
            
            return bestMove;
        }

        /// <summary>
        /// Order moves for better alpha-beta pruning
        /// Priority: Captures > Center positions > Others
        /// </summary>
        private List<Move> OrderMoves(List<Move> moves, GameState state)
        {
            var ordered = moves.OrderByDescending(move =>
            {
                int score = 0;
                
                // Captures are highest priority
                if (move.IsCapture)
                    score += 1000;
                
                // Center positions are valuable
                int[] centerPositions = { 8, 9, 10, 11, 14, 15, 16 };
                if (move.IsPlacement && centerPositions.Contains(move.To.Index))
                    score += 100;
                else if (!move.IsPlacement && centerPositions.Contains(move.To.Index))
                    score += 50;
                
                // Moves that increase mobility
                var newState = state.Clone();
                newState.ApplyMove(move);
                score += newState.GetLegalMoves().Count;
                
                return score;
            }).ToList();
            
            return ordered;
        }

        /// <summary>
        /// Get opening book move for Hard mode
        /// Now with randomized variation selection for unpredictability
        /// </summary>
        private int? GetOpeningBookMove(GameState state)
        {
            // Only use opening book in early game
            int piecesPlaced = state.TigersPlaced + state.GoatsPlaced;
            if (piecesPlaced > 8) // Extended from 6 to cover more opening
                return null;
            
            // Randomly select from available openings for variety
            var random = new System.Random();
            string[] tigerKeys = { "tiger_opening_1", "tiger_opening_2", "tiger_opening_3", "tiger_opening_4" };
            string[] goatKeys = { "goat_opening_1", "goat_opening_2", "goat_opening_3", "goat_opening_4", "goat_opening_5" };
            
            string key;
            if (aiPlayer == Player.Tiger)
            {
                key = tigerKeys[random.Next(tigerKeys.Length)];
            }
            else
            {
                key = goatKeys[random.Next(goatKeys.Length)];
            }
            
            if (OpeningBook.TryGetValue(key, out int[] positions))
            {
                // Find first available position from selected opening
                foreach (var pos in positions)
                {
                    if (state.Board.IsEmpty(new BoardPosition(pos)))
                    {
                        return pos;
                    }
                }
            }
            
            return null;
        }

        /// <summary>
        /// Minimax with alpha-beta pruning
        /// </summary>
        private float Minimax(GameState state, int depth, float alpha, float beta, bool maximizing)
        {
            nodesEvaluated++;
            
            // Check timeout to prevent excessive thinking time
            if ((System.DateTime.Now - searchStartTime).TotalSeconds > MaxThinkingTimeSeconds)
            {
                return EvaluatePosition(state); // Return early with current evaluation
            }

            // Terminal conditions
            if (state.IsGameOver)
            {
                if (state.Winner == aiPlayer)
                    return 10000 + depth; // Prefer faster wins
                else
                    return -10000 - depth; // Prefer slower losses
            }

            if (depth == 0)
            {
                return EvaluatePosition(state);
            }

            var moves = state.GetLegalMoves();
            if (moves.Count == 0)
            {
                // No moves available - opponent wins
                return maximizing ? -10000 : 10000;
            }

            // Order moves for better pruning (not in Easy mode at leaf nodes)
            if (difficulty != DifficultyLevel.Easy && depth > 1)
            {
                moves = OrderMoves(moves, state);
            }

            if (maximizing)
            {
                float maxEval = float.NegativeInfinity;
                foreach (var move in moves)
                {
                    var newState = state.Clone();
                    newState.ApplyMove(move);
                    
                    float eval = Minimax(newState, depth - 1, alpha, beta, false);
                    maxEval = System.Math.Max(maxEval, eval);
                    alpha = System.Math.Max(alpha, eval);
                    
                    if (beta <= alpha)
                        break; // Beta cutoff
                }
                return maxEval;
            }
            else
            {
                float minEval = float.PositiveInfinity;
                foreach (var move in moves)
                {
                    var newState = state.Clone();
                    newState.ApplyMove(move);
                    
                    float eval = Minimax(newState, depth - 1, alpha, beta, true);
                    minEval = System.Math.Min(minEval, eval);
                    beta = System.Math.Min(beta, eval);
                    
                    if (beta <= alpha)
                        break; // Alpha cutoff
                }
                return minEval;
            }
        }

        /// <summary>
        /// Evaluate a board position based on difficulty level
        /// </summary>
        private float EvaluatePosition(GameState state)
        {
            return difficulty switch
            {
                DifficultyLevel.Easy => EvaluatePositionEasy(state),
                DifficultyLevel.Medium => EvaluatePositionMedium(state),
                DifficultyLevel.Hard => EvaluatePositionHard(state),
                _ => EvaluatePositionMedium(state)
            };
        }

        /// <summary>
        /// Easy evaluation: Only basic material counting
        /// </summary>
        private float EvaluatePositionEasy(GameState state)
        {
            float score = 0;

            if (aiPlayer == Player.Tiger)
            {
                // Tiger: just count captured goats
                score += state.GoatsCaptured * 100;
                
                // Very basic mobility
                if (state.CurrentPlayer == Player.Tiger)
                {
                    score += state.GetLegalMoves().Count * 2;
                }
            }
            else
            {
                // Goat: penalize captures
                score -= state.GoatsCaptured * 150;
                
                // Basic: more goats on board is better
                int goatsOnBoard = state.Board.CountPieces(PieceType.Goat);
                score += goatsOnBoard * 10;
            }

            return score;
        }

        /// <summary>
        /// Medium evaluation: Material + mobility + basic positioning
        /// Enhanced for better tactical play
        /// </summary>
        private float EvaluatePositionMedium(GameState state)
        {
            float score = 0;

            if (aiPlayer == Player.Tiger)
            {
                // Tiger evaluation
                // 1. Material: captured goats (increased further)
                score += state.GoatsCaptured * 200;
                
                // 2. Mobility: number of available moves (increased)
                bool isTigerTurn = state.CurrentPlayer == Player.Tiger;
                int tigerMobility = isTigerTurn ? state.GetLegalMoves().Count : EstimateMoves(state, Player.Tiger);
                score += tigerMobility * 15;
                
                // 3. Goat count: fewer goats on board is better (increased)
                int goatsOnBoard = state.Board.CountPieces(PieceType.Goat);
                score -= goatsOnBoard * 20;
                
                // 4. Positioning: control of center (increased)
                score += EvaluateTigerPositions(state.Board) * 8;
            }
            else
            {
                // Goat evaluation
                // 1. Survival: penalize captured goats heavily (increased)
                score -= state.GoatsCaptured * 280;
                
                // 2. Mobility restriction: reduce tiger mobility (increased)
                int tigerMobility = EstimateMoves(state, Player.Tiger);
                score -= tigerMobility * 20;
                
                // 3. Goats on board: more goats is better (increased)
                int goatsOnBoard = state.Board.CountPieces(PieceType.Goat);
                score += goatsOnBoard * 28;
                
                // 4. Formation: reward blocking positions (increased)
                score += EvaluateGoatFormation(state.Board) * 12;
            }

            return score;
        }

        /// <summary>
        /// Hard evaluation: All medium features + threats + endgame + advanced tactics
        /// DRASTICALLY TUNED for MUCH stronger play
        /// </summary>
        private float EvaluatePositionHard(GameState state)
        {
            float score = EvaluatePositionMedium(state);
            
            if (aiPlayer == Player.Tiger)
            {
                // Advanced tiger evaluation - MUCH more aggressive
                // 1. Threat detection: positions where tiger can capture next turn (DOUBLED from 40)
                score += DetectTigerThreats(state) * 80;
                
                // 2. Endgame knowledge: when close to winning, prioritize captures (TRIPLED from 80)
                if (state.GoatsCaptured >= 3)
                {
                    score += state.GoatsCaptured * 200; // Massive reward near win
                }
                else if (state.GoatsCaptured >= 2)
                {
                    score += state.GoatsCaptured * 120; // Strong reward for progress
                }
                
                // 3. Trap creation: positions that force goats into bad spots (DOUBLED from 25)
                score += EvaluateTraps(state) * 50;
                
                // 4. Control key positions (center + intersections) (DOUBLED from 30)
                score += EvaluateKeyPositionControl(state, Player.Tiger) * 60;
                
                // 5. Aggressive positioning near multiple goats
                score += EvaluateAggressivePositioning(state) * 40;
            }
            else
            {
                // Advanced goat evaluation - MUCH more defensive
                // 1. Defensive coverage: how many tigers are blocked (DOUBLED from 45)
                score += EvaluateTigerBlocking(state) * 90;
                
                // 2. Wall formation: connected goats that limit tiger movement (DOUBLED from 35)
                score += EvaluateWallFormation(state) * 70;
                
                // 3. Sacrifice prevention: don't leave goats vulnerable (TRIPLED from 60)
                score -= DetectVulnerableGoats(state) * 150;
                
                // 4. Endgame: if few goats left, perfect defense required (TRIPLED from 50)
                int goatsOnBoard = state.Board.CountPieces(PieceType.Goat);
                if (goatsOnBoard < 8 && state.GoatsPlaced >= Board.TotalGoats)
                {
                    // CRITICAL: must block perfectly
                    int tigerMobility = EstimateMoves(state, Player.Tiger);
                    score -= tigerMobility * 120; // MASSIVE penalty for tiger mobility (was 50)
                }
                
                // 5. Extra penalty for being close to losing
                if (state.GoatsCaptured >= 3)
                {
                    score -= 300; // Desperate defensive bonus
                }
            }
            
            return score;
        }

        /// <summary>
        /// Detect positions where tiger can capture on next move
        /// </summary>
        private float DetectTigerThreats(GameState state)
        {
            int threats = 0;
            
            foreach (var tigerPos in state.Board.GetPositionsWithPiece(PieceType.Tiger))
            {
                foreach (var adjacent in state.Board.GetAdjacentPositions(tigerPos))
                {
                    if (state.Board.GetPieceAt(adjacent) == PieceType.Goat)
                    {
                        // Check if there's an empty landing spot
                        var middle = state.Board.GetMiddlePosition(tigerPos, adjacent);
                        if (middle.HasValue)
                        {
                            foreach (var landing in state.Board.GetAdjacentPositions(adjacent))
                            {
                                if (state.Board.IsEmpty(landing) && landing != tigerPos)
                                {
                                    threats++;
                                }
                            }
                        }
                    }
                }
            }
            
            return threats;
        }

        /// <summary>
        /// Evaluate trap positions that force goats into bad spots
        /// </summary>
        private float EvaluateTraps(GameState state)
        {
            float score = 0;
            
            // Tigers near corners can trap goats
            int[] cornerPositions = { 1, 6, 13, 18 };
            
            foreach (var tigerPos in state.Board.GetPositionsWithPiece(PieceType.Tiger))
            {
                if (cornerPositions.Contains(tigerPos.Index))
                {
                    // Tiger in corner can trap goats
                    int adjacentGoats = state.Board.GetAdjacentPositions(tigerPos)
                        .Count(adj => state.Board.GetPieceAt(adj) == PieceType.Goat);
                    score += adjacentGoats * 2;
                }
            }
            
            return score;
        }

        /// <summary>
        /// Evaluate control of key strategic positions
        /// </summary>
        private float EvaluateKeyPositionControl(GameState state, Player player)
        {
            float score = 0;
            var pieceType = player == Player.Tiger ? PieceType.Tiger : PieceType.Goat;
            
            // Key positions: center and major intersections
            int[] keyPositions = { 8, 9, 10, 11, 14, 15, 16 };
            
            foreach (var pos in state.Board.GetPositionsWithPiece(pieceType))
            {
                if (keyPositions.Contains(pos.Index))
                {
                    score += 1;
                }
            }
            
            return score;
        }

        /// <summary>
        /// Evaluate how well goats are blocking tigers
        /// </summary>
        private float EvaluateTigerBlocking(GameState state)
        {
            float score = 0;
            
            foreach (var tigerPos in state.Board.GetPositionsWithPiece(PieceType.Tiger))
            {
                int adjacentGoats = state.Board.GetAdjacentPositions(tigerPos)
                    .Count(adj => state.Board.GetPieceAt(adj) == PieceType.Goat);
                
                int emptyAdjacent = state.Board.GetAdjacentPositions(tigerPos)
                    .Count(adj => state.Board.IsEmpty(adj));
                
                // Tiger is well-blocked if few empty spaces
                if (emptyAdjacent <= 1)
                    score += 3;
                else if (emptyAdjacent <= 2)
                    score += 1;
            }
            
            return score;
        }

        /// <summary>
        /// Evaluate wall formations (connected goats)
        /// </summary>
        private float EvaluateWallFormation(GameState state)
        {
            float score = 0;
            var goatPositions = state.Board.GetPositionsWithPiece(PieceType.Goat).ToList();
            
            // Reward chains of connected goats
            foreach (var goat in goatPositions)
            {
                int adjacentGoats = state.Board.GetAdjacentPositions(goat)
                    .Count(adj => state.Board.GetPieceAt(adj) == PieceType.Goat);
                
                // Exponential reward for longer chains
                score += adjacentGoats * adjacentGoats;
            }
            
            return score;
        }

        /// <summary>
        /// Detect vulnerable goats (can be captured easily)
        /// </summary>
        private float DetectVulnerableGoats(GameState state)
        {
            int vulnerable = 0;
            
            foreach (var goatPos in state.Board.GetPositionsWithPiece(PieceType.Goat))
            {
                // Check if any tiger can capture this goat
                foreach (var tigerPos in state.Board.GetPositionsWithPiece(PieceType.Tiger))
                {
                    if (state.Board.AreAdjacent(tigerPos, goatPos))
                    {
                        // Check if there's an empty landing spot
                        foreach (var landing in state.Board.GetAdjacentPositions(goatPos))
                        {
                            if (state.Board.IsEmpty(landing) && landing != tigerPos)
                            {
                                var middle = state.Board.GetMiddlePosition(tigerPos, landing);
                                if (middle.HasValue && middle.Value == goatPos)
                                {
                                    vulnerable++;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            
            return vulnerable;
        }

        /// <summary>
        /// Estimate number of legal moves for a player
        /// </summary>
        private int EstimateMoves(GameState state, Player player)
        {
            var pieceType = player == Player.Tiger ? PieceType.Tiger : PieceType.Goat;
            int moveCount = 0;
            
            foreach (var pos in state.Board.GetPositionsWithPiece(pieceType))
            {
                foreach (var adjacent in state.Board.GetAdjacentPositions(pos))
                {
                    if (state.Board.IsEmpty(adjacent))
                    {
                        moveCount++;
                    }
                }
                
                // Count potential captures for tigers
                if (player == Player.Tiger && state.TigersPlaced >= 3)
                {
                    foreach (var adjacent in state.Board.GetAdjacentPositions(pos))
                    {
                        if (state.Board.GetPieceAt(adjacent) == PieceType.Goat)
                        {
                            foreach (var landing in state.Board.GetAdjacentPositions(adjacent))
                            {
                                if (state.Board.IsEmpty(landing) && landing != pos)
                                {
                                    var middle = state.Board.GetMiddlePosition(pos, landing);
                                    if (middle.HasValue && middle.Value == adjacent)
                                    {
                                        moveCount++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            
            return moveCount;
        }

        /// <summary>
        /// Evaluate tiger positioning (center control)
        /// </summary>
        private float EvaluateTigerPositions(Board board)
        {
            float score = 0;
            
            // Center positions are more valuable
            int[] centerPositions = { 8, 9, 10, 11, 14, 15, 16 };
            int[] strongPositions = { 14, 15 }; // Very central
            
            foreach (var pos in board.GetPositionsWithPiece(PieceType.Tiger))
            {
                if (strongPositions.Contains(pos.Index))
                    score += 20;
                else if (centerPositions.Contains(pos.Index))
                    score += 10;
                    
                // Reward tigers with more adjacent goats (capture opportunities)
                int adjacentGoats = board.GetAdjacentPositions(pos)
                    .Count(adj => board.GetPieceAt(adj) == PieceType.Goat);
                score += adjacentGoats * 5;
            }
            
            return score;
        }

        /// <summary>
        /// Evaluate aggressive tiger positioning (for Hard mode)
        /// Rewards tigers that are positioned to threaten multiple goats
        /// </summary>
        private float EvaluateAggressivePositioning(GameState state)
        {
            float score = 0;
            
            foreach (var tigerPos in state.Board.GetPositionsWithPiece(PieceType.Tiger))
            {
                int threatenedGoats = 0;
                
                // Count goats this tiger can potentially capture
                foreach (var adjacent in state.Board.GetAdjacentPositions(tigerPos))
                {
                    if (state.Board.GetPieceAt(adjacent) == PieceType.Goat)
                    {
                        // Check if capture is possible (empty landing spot)
                        foreach (var landing in state.Board.GetAdjacentPositions(adjacent))
                        {
                            if (state.Board.IsEmpty(landing) && landing != tigerPos)
                            {
                                var middle = state.Board.GetMiddlePosition(tigerPos, landing);
                                if (middle.HasValue && middle.Value == adjacent)
                                {
                                    threatenedGoats++;
                                    break;
                                }
                            }
                        }
                    }
                }
                
                // Exponential reward for threatening multiple goats
                if (threatenedGoats >= 2)
                {
                    score += threatenedGoats * threatenedGoats * 10; // Fork bonus!
                }
                else if (threatenedGoats == 1)
                {
                    score += 5;
                }
            }
            
            return score;
        }

        /// <summary>
        /// Evaluate goat formation (blocking effectiveness)
        /// </summary>
        private float EvaluateGoatFormation(Board board)
        {
            float score = 0;
            
            var goatPositions = board.GetPositionsWithPiece(PieceType.Goat).ToList();
            
            // Reward goats that are adjacent to other goats (formations)
            foreach (var goat in goatPositions)
            {
                int adjacentGoats = board.GetAdjacentPositions(goat)
                    .Count(adj => board.GetPieceAt(adj) == PieceType.Goat);
                score += adjacentGoats * 3;
                
                // Reward goats near tigers (blocking)
                int adjacentTigers = board.GetAdjacentPositions(goat)
                    .Count(adj => board.GetPieceAt(adj) == PieceType.Tiger);
                score += adjacentTigers * 8;
            }
            
            return score;
        }

        public int GetNodesEvaluated()
        {
            return nodesEvaluated;
        }
        
        public DifficultyLevel GetDifficulty()
        {
            return difficulty;
        }
    }
}
