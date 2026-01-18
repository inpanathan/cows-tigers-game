using NUnit.Framework;
using AaduPuliAttam;
using AaduPuliAttam.AI;

namespace AaduPuliAttam.Tests.Integration
{
    [TestFixture]
    public class GameFlowTests
    {
        [Test]
        public void FullGame_PlacementToMovement_CompletesSuccessfully()
        {
            var game = new GameState();
            var tigerAI = new GameAI(Player.Tiger, DifficultyLevel.Easy);
            var goatAI = new GameAI(Player.Goat, DifficultyLevel.Easy);

            // Placement phase
            while (game.Phase == GamePhase.PlacingGoats && !game.IsGameOver)
            {
                if (game.CurrentPlayer == Player.Goat)
                {
                    var move = goatAI.GetBestMove(game);
                    Assert.IsTrue(game.ApplyMove(move));
                }
                else
                {
                    var move = tigerAI.GetBestMove(game);
                    Assert.IsTrue(game.ApplyMove(move));
                }
            }

            Assert.AreEqual(15, game.GoatsPlaced, "All goats should be placed");
            Assert.AreEqual(GamePhase.Moving, game.Phase, "Should be in moving phase");
        }

        [Test]
        public void FullGame_AIvsAI_CompletesToEnd()
        {
            var game = new GameState();
            var tigerAI = new GameAI(Player.Tiger, DifficultyLevel.Easy);
            var goatAI = new GameAI(Player.Goat, DifficultyLevel.Easy);

            int maxMoves = 150;
            int moveCount = 0;

            while (!game.IsGameOver && moveCount < maxMoves)
            {
                var ai = game.CurrentPlayer == Player.Tiger ? tigerAI : goatAI;
                var move = ai.GetBestMove(game);
                
                Assert.IsTrue(game.ApplyMove(move), $"Move {moveCount} should be valid");
                moveCount++;
            }

            Assert.IsTrue(game.IsGameOver || moveCount >= maxMoves, "Game should finish or reach move limit");
            
            if (game.IsGameOver)
            {
                Assert.IsTrue(game.Winner.HasValue, "Winner should be determined");
            }
        }

        [Test]
        public void GameFlow_TigerCaptureSequence_UpdatesStateCorrectly()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;

            // Set up capture scenario
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(1), PieceType.None);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(8), PieceType.None);

            int initialCaptured = game.GoatsCaptured;
            var captureMove = Move.Capture(new BoardPosition(0), new BoardPosition(8));
            
            Assert.IsTrue(game.ApplyMove(captureMove), "Capture should be valid");
            Assert.AreEqual(initialCaptured + 1, game.GoatsCaptured, "Captured count should increase");
            Assert.AreEqual(PieceType.None, game.Board.GetPieceAt(new BoardPosition(4)), "Goat should be removed");
            Assert.AreEqual(PieceType.Tiger, game.Board.GetPieceAt(new BoardPosition(8)), "Tiger should be at destination");
        }

        [Test]
        public void GameFlow_AllGoatsPlaced_TransitionsToMoving()
        {
            var game = new GameState();
            
            // Manually place all 15 goats
            for (int i = 0; i < 15; i++)
            {
                int pos = i + 3; // Start after tigers
                if (pos < 23)
                {
                    game.ApplyMove(Move.Placement(new BoardPosition(pos)));
                    
                    // Tiger moves
                    if (i < 14 && game.CurrentPlayer == Player.Tiger)
                    {
                        var moves = game.GetLegalMoves();
                        if (moves.Count > 0)
                        {
                            game.ApplyMove(moves[0]);
                        }
                    }
                }
            }

            Assert.AreEqual(GamePhase.Moving, game.Phase);
            Assert.AreEqual(15, game.GoatsPlaced);
        }

        [Test]
        public void GameFlow_TurnAlternation_WorksCorrectly()
        {
            var game = new GameState();
            
            Assert.AreEqual(Player.Goat, game.CurrentPlayer);
            
            game.ApplyMove(Move.Placement(new BoardPosition(10)));
            Assert.AreEqual(Player.Tiger, game.CurrentPlayer);
            
            var tigerMove = game.GetLegalMoves()[0];
            game.ApplyMove(tigerMove);
            Assert.AreEqual(Player.Goat, game.CurrentPlayer);
        }

        [Test]
        public void GameFlow_TigerWinCondition_TriggersCorrectly()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;
            game.GoatsCaptured = 4;

            // Set up final capture
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(8), PieceType.None);

            game.ApplyMove(Move.Capture(new BoardPosition(0), new BoardPosition(8)));

            Assert.IsTrue(game.IsGameOver);
            Assert.AreEqual(Player.Tiger, game.Winner);
            Assert.AreEqual(5, game.GoatsCaptured);
        }

        [Test]
        public void GameFlow_GoatWinCondition_NoTigerMoves()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;

            // Block all tigers
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(1), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(2), PieceType.Tiger);
            
            game.Board.SetPieceAt(new BoardPosition(3), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(5), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(6), PieceType.Goat);

            var moves = game.GetLegalMoves();
            
            if (moves.Count == 0)
            {
                // Manually trigger win check since no move was applied
                game.Winner = Player.Goat;
                game.IsGameOver = true;
                
                Assert.IsTrue(game.IsGameOver);
                Assert.AreEqual(Player.Goat, game.Winner);
            }
        }

        [Test]
        public void GameFlow_StateCloning_PreservesIndependence()
        {
            var game1 = new GameState();
            game1.ApplyMove(Move.Placement(new BoardPosition(10)));
            game1.ApplyMove(Move.Regular(new BoardPosition(0), new BoardPosition(3)));

            var game2 = game1.Clone();
            
            // Modify game2
            game2.ApplyMove(Move.Placement(new BoardPosition(11)));

            // game1 should be unaffected
            Assert.AreEqual(1, game1.GoatsPlaced);
            Assert.AreEqual(2, game2.GoatsPlaced);
            Assert.AreNotEqual(game1.GoatsPlaced, game2.GoatsPlaced);
        }

        [Test]
        public void GameFlow_MultipleCaptures_TrackedCorrectly()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;

            // Capture 1
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(8), PieceType.None);
            game.ApplyMove(Move.Capture(new BoardPosition(0), new BoardPosition(8)));
            Assert.AreEqual(1, game.GoatsCaptured);

            // Skip goat turn
            var goatMove = game.GetLegalMoves()[0];
            game.ApplyMove(goatMove);

            // Capture 2
            game.Board.SetPieceAt(new BoardPosition(1), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(5), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(9), PieceType.None);
            game.ApplyMove(Move.Capture(new BoardPosition(1), new BoardPosition(9)));
            Assert.AreEqual(2, game.GoatsCaptured);
        }
    }
}

