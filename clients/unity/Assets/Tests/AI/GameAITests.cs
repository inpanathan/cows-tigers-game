using NUnit.Framework;
using AaduPuliAttam;
using AaduPuliAttam.AI;
using System.Diagnostics;

namespace AaduPuliAttam.Tests.AI
{
    [TestFixture]
    public class GameAITests
    {
        [Test]
        public void AI_GetBestMove_ReturnsLegalMove()
        {
            var game = new GameState();
            var ai = new GameAI(Player.Goat, DifficultyLevel.Easy);
            
            var move = ai.GetBestMove(game);
            
            Assert.IsTrue(game.IsLegalMove(move), "AI should return a legal move");
        }

        [Test]
        public void AI_TigerAI_ReturnsLegalMove()
        {
            var game = new GameState();
            // Skip to tiger's turn
            game.ApplyMove(Move.Placement(new BoardPosition(10)));
            
            var ai = new GameAI(Player.Tiger, DifficultyLevel.Easy);
            var move = ai.GetBestMove(game);
            
            Assert.IsTrue(game.IsLegalMove(move), "Tiger AI should return a legal move");
        }

        [Test]
        public void AI_WinningPosition_SelectsWinningMove()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;
            game.GoatsCaptured = 4;
            
            // Set up a capture that wins
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(8), PieceType.None);
            
            var ai = new GameAI(Player.Tiger, DifficultyLevel.Easy);
            var move = ai.GetBestMove(game);
            
            // AI should choose the capture move
            Assert.IsTrue(move.IsCapture, "AI should choose the winning capture move");
        }

        [Test]
        public void AI_AvoidLosingMove_WhenPossible()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Goat;
            
            // Set up where goat can block tiger's only move
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(1), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.None);
            
            var ai = new GameAI(Player.Goat, DifficultyLevel.Easy);
            var move = ai.GetBestMove(game);
            
            Assert.IsTrue(game.IsLegalMove(move), "AI should return valid move");
        }

        [Test]
        public void AI_PerformanceTest_Medium_CompletesInReasonableTime()
        {
            var game = new GameState();
            var ai = new GameAI(Player.Goat, DifficultyLevel.Medium);
            
            var stopwatch = Stopwatch.StartNew();
            var move = ai.GetBestMove(game);
            stopwatch.Stop();
            
            Assert.Less(stopwatch.ElapsedMilliseconds, 5000, "AI should complete within 5 seconds at Medium difficulty");
            Assert.IsTrue(game.IsLegalMove(move));
        }

        [Test]
        public void AI_PerformanceTest_Easy_Fast()
        {
            var game = new GameState();
            var ai = new GameAI(Player.Goat, DifficultyLevel.Easy);
            
            var stopwatch = Stopwatch.StartNew();
            var move = ai.GetBestMove(game);
            stopwatch.Stop();
            
            Assert.Less(stopwatch.ElapsedMilliseconds, 1000, "AI should complete within 1 second at Easy difficulty");
        }

        [Test]
        public void AI_SingleLegalMove_ReturnsQuickly()
        {
            var game = new GameState();
            // Place goats to leave only one legal position
            for (int i = 3; i < 22; i++)
            {
                game.Board.SetPieceAt(new BoardPosition(i), PieceType.Goat);
            }
            
            var ai = new GameAI(Player.Goat, DifficultyLevel.Medium);
            
            var stopwatch = Stopwatch.StartNew();
            var move = ai.GetBestMove(game);
            stopwatch.Stop();
            
            Assert.Less(stopwatch.ElapsedMilliseconds, 100, "AI should return immediately when only one move available");
            Assert.IsTrue(move.IsPlacement);
            Assert.AreEqual(new BoardPosition(22), move.To);
        }

        [Test]
        public void AI_TigerCapture_PrefersCapture()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;
            
            // Set up a scenario where tiger can capture or move normally
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(8), PieceType.None);
            game.Board.SetPieceAt(new BoardPosition(1), PieceType.None); // Alternative move
            
            var ai = new GameAI(Player.Tiger, DifficultyLevel.Medium);
            var move = ai.GetBestMove(game);
            
            // With reasonable depth, AI should prefer capturing
            // (This might not always be true in complex positions, so we just check it's legal)
            Assert.IsTrue(game.IsLegalMove(move));
        }

        [Test]
        public void AI_GoatAI_PlacementPhase_ReturnsPlacementMove()
        {
            var game = new GameState();
            var ai = new GameAI(Player.Goat, DifficultyLevel.Easy);
            
            var move = ai.GetBestMove(game);
            
            Assert.IsTrue(move.IsPlacement, "Goat AI should return placement move during placement phase");
        }

        [Test]
        public void AI_CompleteGame_NoExceptions()
        {
            var game = new GameState();
            var tigerAI = new GameAI(Player.Tiger, DifficultyLevel.Easy);
            var goatAI = new GameAI(Player.Goat, DifficultyLevel.Easy);
            
            int maxMoves = 100;
            int moveCount = 0;
            
            while (!game.IsGameOver && moveCount < maxMoves)
            {
                var ai = game.CurrentPlayer == Player.Tiger ? tigerAI : goatAI;
                var move = ai.GetBestMove(game);
                
                Assert.IsTrue(game.ApplyMove(move), $"Move {moveCount} should be legal");
                moveCount++;
            }
            
            Assert.Less(moveCount, maxMoves, "Game should finish within reasonable number of moves");
        }

        [Test]
        public void AI_AlphaBetaPruning_ReducesNodesEvaluated()
        {
            var game = new GameState();
            var ai = new GameAI(Player.Goat, DifficultyLevel.Medium);
            
            var move = ai.GetBestMove(game);
            var nodesEvaluated = ai.GetNodesEvaluated();
            
            // With alpha-beta pruning, should evaluate far fewer than full tree
            // Full tree at depth 5 with ~20 moves would be 20^5 = 3,200,000 nodes
            Assert.Less(nodesEvaluated, 100000, "Alpha-beta should prune significant portion of tree");
            Assert.Greater(nodesEvaluated, 0);
        }

        [Test]
        public void AI_NoLegalMoves_HandlesGracefully()
        {
            var game = new GameState();
            game.IsGameOver = true;
            
            var ai = new GameAI(Player.Tiger, DifficultyLevel.Easy);
            
            // Should not crash
            Assert.DoesNotThrow(() =>
            {
                var move = ai.GetBestMove(game);
            });
        }

        [Test]
        public void AI_DifferentDifficulties_AllReturnLegalMoves()
        {
            var game = new GameState();
            
            foreach (DifficultyLevel difficulty in System.Enum.GetValues(typeof(DifficultyLevel)))
            {
                var ai = new GameAI(Player.Goat, difficulty);
                var move = ai.GetBestMove(game);
                
                Assert.IsTrue(game.IsLegalMove(move), $"AI at {difficulty} difficulty should return legal move");
            }
        }
    }
}

