using NUnit.Framework;
using AaduPuliAttam;

namespace AaduPuliAttam.Tests
{
    [TestFixture]
    public class BoardTests
    {
        [Test]
        public void Board_Initialize_HasCorrectTotalPositions()
        {
            var board = new Board();
            Assert.AreEqual(23, Board.TotalPositions);
        }

        [Test]
        public void Board_InitializeStartingPosition_PlacesTigersCorrectly()
        {
            var board = new Board();
            board.InitializeStartingPosition();

            Assert.AreEqual(PieceType.Tiger, board.GetPieceAt(new BoardPosition(0)));
            Assert.AreEqual(PieceType.Tiger, board.GetPieceAt(new BoardPosition(1)));
            Assert.AreEqual(PieceType.Tiger, board.GetPieceAt(new BoardPosition(2)));
            
            // Other positions should be empty
            Assert.AreEqual(PieceType.None, board.GetPieceAt(new BoardPosition(3)));
            Assert.AreEqual(PieceType.None, board.GetPieceAt(new BoardPosition(22)));
        }

        [Test]
        public void Board_SetAndGetPiece_WorksCorrectly()
        {
            var board = new Board();
            var pos = new BoardPosition(5);
            
            board.SetPieceAt(pos, PieceType.Goat);
            Assert.AreEqual(PieceType.Goat, board.GetPieceAt(pos));
            
            board.SetPieceAt(pos, PieceType.None);
            Assert.AreEqual(PieceType.None, board.GetPieceAt(pos));
        }

        [Test]
        public void Board_IsEmpty_ReturnsCorrectValue()
        {
            var board = new Board();
            var pos = new BoardPosition(10);
            
            Assert.IsTrue(board.IsEmpty(pos));
            
            board.SetPieceAt(pos, PieceType.Goat);
            Assert.IsFalse(board.IsEmpty(pos));
        }

        [Test]
        public void Board_AreAdjacent_Position0And1_ReturnsTrue()
        {
            var board = new Board();
            var pos0 = new BoardPosition(0);
            var pos1 = new BoardPosition(1);
            
            Assert.IsTrue(board.AreAdjacent(pos0, pos1));
            Assert.IsTrue(board.AreAdjacent(pos1, pos0)); // Bidirectional
        }

        [Test]
        public void Board_AreAdjacent_NonAdjacentPositions_ReturnsFalse()
        {
            var board = new Board();
            var pos0 = new BoardPosition(0);
            var pos22 = new BoardPosition(22);
            
            Assert.IsFalse(board.AreAdjacent(pos0, pos22));
        }

        [Test]
        public void Board_GetAdjacentPositions_Position0_ReturnsCorrectAdjacents()
        {
            var board = new Board();
            var adjacents = board.GetAdjacentPositions(new BoardPosition(0));
            
            var adjacentList = new System.Collections.Generic.List<BoardPosition>(adjacents);
            Assert.AreEqual(3, adjacentList.Count);
            Assert.Contains(new BoardPosition(1), adjacentList);
            Assert.Contains(new BoardPosition(3), adjacentList);
            Assert.Contains(new BoardPosition(4), adjacentList);
        }

        [Test]
        public void Board_GetAdjacentPositions_Position14_ReturnsCorrectAdjacents()
        {
            var board = new Board();
            var adjacents = board.GetAdjacentPositions(new BoardPosition(14));
            
            var adjacentList = new System.Collections.Generic.List<BoardPosition>(adjacents);
            Assert.AreEqual(6, adjacentList.Count); // Middle positions have 6 adjacents
        }

        [Test]
        public void Board_GetMiddlePosition_ValidJump_ReturnsMiddle()
        {
            var board = new Board();
            var from = new BoardPosition(0);
            var to = new BoardPosition(8);
            
            var middle = board.GetMiddlePosition(from, to);
            Assert.IsTrue(middle.HasValue);
            Assert.AreEqual(new BoardPosition(4), middle.Value);
        }

        [Test]
        public void Board_GetMiddlePosition_NonJump_ReturnsNull()
        {
            var board = new Board();
            var from = new BoardPosition(0);
            var to = new BoardPosition(22);
            
            var middle = board.GetMiddlePosition(from, to);
            Assert.IsFalse(middle.HasValue);
        }

        [Test]
        public void Board_CountPieces_CountsCorrectly()
        {
            var board = new Board();
            board.InitializeStartingPosition();
            
            Assert.AreEqual(3, board.CountPieces(PieceType.Tiger));
            Assert.AreEqual(0, board.CountPieces(PieceType.Goat));
            
            board.SetPieceAt(new BoardPosition(10), PieceType.Goat);
            board.SetPieceAt(new BoardPosition(11), PieceType.Goat);
            
            Assert.AreEqual(3, board.CountPieces(PieceType.Tiger));
            Assert.AreEqual(2, board.CountPieces(PieceType.Goat));
        }

        [Test]
        public void Board_GetPositionsWithPiece_ReturnsCorrectPositions()
        {
            var board = new Board();
            board.InitializeStartingPosition();
            
            var tigerPositions = new System.Collections.Generic.List<BoardPosition>(
                board.GetPositionsWithPiece(PieceType.Tiger));
            
            Assert.AreEqual(3, tigerPositions.Count);
            Assert.Contains(new BoardPosition(0), tigerPositions);
            Assert.Contains(new BoardPosition(1), tigerPositions);
            Assert.Contains(new BoardPosition(2), tigerPositions);
        }

        [Test]
        public void Board_Clone_CreatesIndependentCopy()
        {
            var board1 = new Board();
            board1.InitializeStartingPosition();
            
            var board2 = board1.Clone();
            
            // Modify board2
            board2.SetPieceAt(new BoardPosition(10), PieceType.Goat);
            
            // board1 should be unchanged
            Assert.AreEqual(PieceType.None, board1.GetPieceAt(new BoardPosition(10)));
            Assert.AreEqual(PieceType.Goat, board2.GetPieceAt(new BoardPosition(10)));
        }

        [Test]
        public void BoardPosition_Equality_WorksCorrectly()
        {
            var pos1 = new BoardPosition(5);
            var pos2 = new BoardPosition(5);
            var pos3 = new BoardPosition(10);
            
            Assert.AreEqual(pos1, pos2);
            Assert.AreNotEqual(pos1, pos3);
            Assert.IsTrue(pos1 == pos2);
            Assert.IsTrue(pos1 != pos3);
        }
    }
}

