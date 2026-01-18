using NUnit.Framework;
using AaduPuliAttam;
using System.Linq;

namespace AaduPuliAttam.Tests
{
    [TestFixture]
    public class GameStateTests
    {
        [Test]
        public void GameState_Initialize_StartsWithGoatPlayer()
        {
            var game = new GameState();
            Assert.AreEqual(Player.Goat, game.CurrentPlayer);
        }

        [Test]
        public void GameState_Initialize_StartsInPlacingPhase()
        {
            var game = new GameState();
            Assert.AreEqual(GamePhase.PlacingGoats, game.Phase);
        }

        [Test]
        public void GameState_Initialize_HasTigersOnBoard()
        {
            var game = new GameState();
            Assert.AreEqual(3, game.Board.CountPieces(PieceType.Tiger));
        }

        [Test]
        public void GameState_GetLegalMoves_PlacementPhase_ReturnsEmptyPositions()
        {
            var game = new GameState();
            var moves = game.GetLegalMoves();
            
            // Should have 20 placement options (23 - 3 tigers)
            Assert.AreEqual(20, moves.Count);
            Assert.IsTrue(moves.All(m => m.IsPlacement));
        }

        [Test]
        public void GameState_ApplyMove_PlaceGoat_IncrementsGoatsPlaced()
        {
            var game = new GameState();
            var move = Move.Placement(new BoardPosition(10));
            
            Assert.IsTrue(game.ApplyMove(move));
            Assert.AreEqual(1, game.GoatsPlaced);
            Assert.AreEqual(PieceType.Goat, game.Board.GetPieceAt(new BoardPosition(10)));
        }

        [Test]
        public void GameState_ApplyMove_SwitchesPlayer()
        {
            var game = new GameState();
            Assert.AreEqual(Player.Goat, game.CurrentPlayer);
            
            var move = Move.Placement(new BoardPosition(10));
            game.ApplyMove(move);
            
            Assert.AreEqual(Player.Tiger, game.CurrentPlayer);
        }

        [Test]
        public void GameState_ApplyMove_After15Goats_EntersMovingPhase()
        {
            var game = new GameState();
            
            // Place 15 goats
            for (int i = 3; i < 18; i++)
            {
                var move = Move.Placement(new BoardPosition(i));
                game.ApplyMove(move);
                
                // Tigers move (just pass a legal tiger move)
                if (i < 17)
                {
                    var tigerMoves = game.GetLegalMoves();
                    if (tigerMoves.Count > 0)
                        game.ApplyMove(tigerMoves[0]);
                }
            }
            
            Assert.AreEqual(15, game.GoatsPlaced);
            Assert.AreEqual(GamePhase.Moving, game.Phase);
        }

        [Test]
        public void GameState_GetLegalMoves_MovingPhase_ReturnsAdjacentMoves()
        {
            var game = new GameState();
            
            // Skip to moving phase by placing all goats
            PlaceAllGoats(game);
            
            Assert.AreEqual(GamePhase.Moving, game.Phase);
            
            // Get moves (should be goat's turn or tiger's turn)
            var moves = game.GetLegalMoves();
            Assert.Greater(moves.Count, 0);
            Assert.IsFalse(moves.Any(m => m.IsPlacement));
        }

        [Test]
        public void GameState_ApplyMove_InvalidMove_ReturnsFalse()
        {
            var game = new GameState();
            
            // Try to place on occupied position
            var invalidMove = Move.Placement(new BoardPosition(0)); // Tiger is here
            
            Assert.IsFalse(game.ApplyMove(invalidMove));
        }

        [Test]
        public void GameState_TigerCapture_RemovesGoatAndIncrementsCounter()
        {
            var game = new GameState();
            
            // Set up a capture scenario
            // Place tiger at 0, goat at 4, capture to 8
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(8), PieceType.None);
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;
            
            var captureMove = Move.Capture(new BoardPosition(0), new BoardPosition(8));
            Assert.IsTrue(game.ApplyMove(captureMove));
            
            Assert.AreEqual(1, game.GoatsCaptured);
            Assert.AreEqual(PieceType.None, game.Board.GetPieceAt(new BoardPosition(4)));
            Assert.AreEqual(PieceType.Tiger, game.Board.GetPieceAt(new BoardPosition(8)));
        }

        [Test]
        public void GameState_TigerWin_After5Captures()
        {
            var game = new GameState();
            game.GoatsCaptured = 4;
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;
            
            // Set up one more capture
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(8), PieceType.None);
            
            var captureMove = Move.Capture(new BoardPosition(0), new BoardPosition(8));
            game.ApplyMove(captureMove);
            
            Assert.IsTrue(game.IsGameOver);
            Assert.AreEqual(Player.Tiger, game.Winner);
        }

        [Test]
        public void GameState_GoatWin_AllTigersBlocked()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;
            
            // Set up scenario where all tigers are blocked
            // Place tigers
            game.Board.SetPieceAt(new BoardPosition(0), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(1), PieceType.Tiger);
            game.Board.SetPieceAt(new BoardPosition(2), PieceType.Tiger);
            
            // Surround with goats
            game.Board.SetPieceAt(new BoardPosition(3), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(4), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(5), PieceType.Goat);
            game.Board.SetPieceAt(new BoardPosition(6), PieceType.Goat);
            
            // Manually check win condition
            var tigerMoves = game.GetLegalMoves();
            if (tigerMoves.Count == 0)
            {
                game.Winner = Player.Goat;
                game.IsGameOver = true;
            }
            
            Assert.AreEqual(0, tigerMoves.Count);
        }

        [Test]
        public void GameState_Clone_CreatesIndependentCopy()
        {
            var game1 = new GameState();
            game1.ApplyMove(Move.Placement(new BoardPosition(10)));
            
            var game2 = game1.Clone();
            
            // Modify game2
            game2.ApplyMove(game2.GetLegalMoves()[0]);
            
            // game1 should be unchanged
            Assert.AreEqual(1, game1.GoatsPlaced);
            Assert.AreNotEqual(game1.GoatsPlaced, game2.GoatsPlaced);
        }

        [Test]
        public void GameState_IsLegalMove_ValidMove_ReturnsTrue()
        {
            var game = new GameState();
            var move = Move.Placement(new BoardPosition(10));
            
            Assert.IsTrue(game.IsLegalMove(move));
        }

        [Test]
        public void GameState_IsLegalMove_InvalidMove_ReturnsFalse()
        {
            var game = new GameState();
            var invalidMove = Move.Placement(new BoardPosition(0)); // Occupied
            
            Assert.IsFalse(game.IsLegalMove(invalidMove));
        }

        [Test]
        public void GameState_RegularMove_MovesCorrectly()
        {
            var game = new GameState();
            game.Phase = GamePhase.Moving;
            game.CurrentPlayer = Player.Tiger;
            
            // Tiger at 0 moves to 3
            var move = Move.Regular(new BoardPosition(0), new BoardPosition(3));
            Assert.IsTrue(game.ApplyMove(move));
            
            Assert.AreEqual(PieceType.None, game.Board.GetPieceAt(new BoardPosition(0)));
            Assert.AreEqual(PieceType.Tiger, game.Board.GetPieceAt(new BoardPosition(3)));
        }

        [Test]
        public void GameState_GetLegalMoves_GameOver_ReturnsEmpty()
        {
            var game = new GameState();
            game.IsGameOver = true;
            game.Winner = Player.Tiger;
            
            var moves = game.GetLegalMoves();
            Assert.AreEqual(0, moves.Count);
        }

        [Test]
        public void Move_Placement_CreatesCorrectMove()
        {
            var move = Move.Placement(new BoardPosition(10));
            
            Assert.IsTrue(move.IsPlacement);
            Assert.IsFalse(move.IsCapture);
            Assert.AreEqual(new BoardPosition(10), move.To);
        }

        [Test]
        public void Move_Regular_CreatesCorrectMove()
        {
            var move = Move.Regular(new BoardPosition(0), new BoardPosition(3));
            
            Assert.IsFalse(move.IsPlacement);
            Assert.IsFalse(move.IsCapture);
            Assert.AreEqual(new BoardPosition(0), move.From);
            Assert.AreEqual(new BoardPosition(3), move.To);
        }

        [Test]
        public void Move_Capture_CreatesCorrectMove()
        {
            var move = Move.Capture(new BoardPosition(0), new BoardPosition(8));
            
            Assert.IsFalse(move.IsPlacement);
            Assert.IsTrue(move.IsCapture);
            Assert.AreEqual(new BoardPosition(0), move.From);
            Assert.AreEqual(new BoardPosition(8), move.To);
        }

        // Helper method to place all goats
        private void PlaceAllGoats(GameState game)
        {
            int goatsPlaced = 0;
            int position = 3; // Start after tigers
            
            while (goatsPlaced < 15 && position < 23)
            {
                if (game.CurrentPlayer == Player.Goat && game.Phase == GamePhase.PlacingGoats)
                {
                    game.ApplyMove(Move.Placement(new BoardPosition(position)));
                    goatsPlaced++;
                    position++;
                }
                else if (game.CurrentPlayer == Player.Tiger)
                {
                    // Tiger's turn, just move a tiger
                    var moves = game.GetLegalMoves();
                    if (moves.Count > 0)
                        game.ApplyMove(moves[0]);
                }
            }
        }
    }
}

