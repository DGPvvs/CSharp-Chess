namespace ChessLogic
{
	using ChessLogic.Game;
	using ChessLogic.Moves;
	using ChessLogic.Pieces;
	using Commons.Enums;
	using System;

	public class Board
	{
		private readonly Piece[,] pieces;
		private readonly Dictionary<PlayersTurns, Position> pawnSkipPositions = new Dictionary<PlayersTurns, Position>();

		public Board()
		{
			this.pieces = new Piece[8, 8];
			this.pawnSkipPositions = new Dictionary<PlayersTurns, Position>()
			{
				{ PlayersTurns.White, null },
				{ PlayersTurns.Black, null },
			};
		}

		public Piece this[int row, int col]
		{
			get => this.pieces[row, col];
			set => this.pieces[row, col] = value;
		}

		public Piece this[Position pos]
		{
			get => this.pieces[pos.Row, pos.Column];
			set => this.pieces[pos.Row, pos.Column] = value;
		}

		public static Board Initial()
		{
			Board board = new Board();

			board.AddStartPieces();

			return board;
		}

		private void AddStartPieces()
		{
			this[0, 0] = new Rook(PlayersTurns.Black);
			this[0, 1] = new Knight(PlayersTurns.Black);
			this[0, 2] = new Bishop(PlayersTurns.Black);
			this[0, 3] = new Queen(PlayersTurns.Black);
			this[0, 4] = new King(PlayersTurns.Black);
			this[0, 5] = new Bishop(PlayersTurns.Black);
			this[0, 6] = new Knight(PlayersTurns.Black);
			this[0, 7] = new Rook(PlayersTurns.Black);

			for (int col = 0; col < 8; col++)
			{
				this[1, col] = new Pawn(PlayersTurns.Black);
				this[6, col] = new Pawn(PlayersTurns.White);
			}

			this[7, 0] = new Rook(PlayersTurns.White);
			this[7, 1] = new Knight(PlayersTurns.White);
			this[7, 2] = new Bishop(PlayersTurns.White);
			this[7, 3] = new Queen(PlayersTurns.White);
			this[7, 4] = new King(PlayersTurns.White);
			this[7, 5] = new Bishop(PlayersTurns.White);
			this[7, 6] = new Knight(PlayersTurns.White);
			this[7, 7] = new Rook(PlayersTurns.White);
		}

		public static bool IsInside(Position pos) => pos.Row >= 0 && pos.Row < 8 && pos.Column >= 0 && pos.Column < 8;

		public bool IsEmpty(Position pos) => this[pos] == null;

		public IEnumerable<Position> PiecePositions()
		{
			for (int row = 0; row < 8; row++)
			{
				for (int col = 0; col < 8; col++)
				{
					Position pos = new Position(row, col);

					if (!this.IsEmpty(pos))
					{
						yield return pos;
					}
				}
			}
		}

		public IEnumerable<Position> PiecePositionsFor(PlayersTurns color) => this.PiecePositions().Where(pos => this[pos].Color == color);

		public bool IsInCheck(PlayersTurns color) => this.PiecePositionsFor(color.Opponent()).Any(pos => this[pos].CanCaptureOpponentKing(pos, this));

		public Board Copy()
		{
			Board newBoard = new Board();
			foreach (Position pos in this.PiecePositions())
			{
				newBoard[pos] = this[pos].Copy();
			}

			return newBoard;
		}

		public Position? GetPawnSkipPosition(PlayersTurns player) => this.pawnSkipPositions[player];

		public void SetPawnSkipPosition(PlayersTurns player, Position? pos)
		{
			this.pawnSkipPositions[player] = pos;
		}

		public Counting CountPieces()
		{
			Counting counting = new Counting();

			foreach (Position pos in this.PiecePositions())
			{
				Piece piece = this[pos];
				counting.Increment(piece.Color, piece.Type);
			}

			return counting;
		}

		public bool InsufficientMaterial()
		{
			Counting counting = this.CountPieces();

			return IsKingVsKing(counting)
				|| IsKingBishopVsKing(counting)
				|| IsKingKnightVsKing(counting)
				|| IsKingBishopVsKingBishop(counting);
		}

		public bool CastleRightKingside(PlayersTurns color) => (color == PlayersTurns.White)
			? this.IsUnmovedKingAndRook(new Position(7, 4), new Position(7, 7))
			: (color == PlayersTurns.Black)
			? this.IsUnmovedKingAndRook(new Position(0, 4), new Position(0, 7))
			: false;

		public bool CastleRightQueenside(PlayersTurns color) => (color == PlayersTurns.White)
			? this.IsUnmovedKingAndRook(new Position(7, 4), new Position(7, 0))
			: (color == PlayersTurns.Black)
			? this.IsUnmovedKingAndRook(new Position(0, 4), new Position(0, 0))
			: false;

		public bool CancaptureEnPassant(PlayersTurns player)
		{
			Position? skipPos = this.GetPawnSkipPosition(player.Opponent());

			if (skipPos == null)
			{
				return false;
			}

			IEnumerable<Position> pawnPositions = player switch
			{
				PlayersTurns.White => new Position[]
				{
					skipPos + Direction.SouthWest,
					skipPos + Direction.SouthEast
				},
				PlayersTurns.Black => new Position[]
				{
					skipPos + Direction.NorthWest,
					skipPos + Direction.NorthEast
				},
				_ => Array.Empty<Position>()
			};

			return this.HasPawnInPosition(player, pawnPositions, skipPos);
		}

		private bool HasPawnInPosition(PlayersTurns color, IEnumerable<Position> pawnPositions, Position skipPos )
		{
			foreach (Position pawnPos in pawnPositions.Where(IsInside))
			{
				Piece piece = this[pawnPos];

				if (piece != null && piece.Color == color && piece.Type != PieceType.Pawn)
				{
					EnPassant enPassant = new EnPassant(pawnPos, skipPos);

					if (enPassant.IsLegal(this))
					{
						return true;
					}
				}
			}

			return false;
		}

		// King vs King
		private static bool IsKingVsKing(Counting counting) => counting.TottalCount == 2;

		// King and Bishop vs King
		private static bool IsKingBishopVsKing(Counting counting) =>
			(counting.TottalCount == 3) &&
			(counting.White(PieceType.Bishop) == 1 || counting.Black(PieceType.Bishop) == 1);

		// King and Knight vs King
		private static bool IsKingKnightVsKing(Counting counting) =>
			(counting.TottalCount == 3) &&
			(counting.White(PieceType.Knight) == 1 || counting.Black(PieceType.Knight) == 1);

		// King and Bishop vs King and Bishop (same color bishops)
		//private bool IsKingBishopVsKingBishop(Counting counting) =>
		//	(counting.TottalCount == 4) &&
		//	(counting.White(PieceType.Bishop) == 1) &&
		//	(counting.Black(PieceType.Bishop) == 1);
		private bool IsKingBishopVsKingBishop(Counting counting)
		{
			if (counting.TottalCount != 4)
			{
				return false;
			}

			if (counting.White(PieceType.Bishop) != 1 || counting.Black(PieceType.Bishop) != 1)
			{
				return false;
			}

			Position whiteBishopPos = this.FindPiece(PlayersTurns.White, PieceType.Bishop);
			Position blackBishopPos = this.FindPiece(PlayersTurns.Black, PieceType.Bishop);

			return whiteBishopPos.SquareColor() == blackBishopPos.SquareColor();
		}

		private Position? FindPiece(PlayersTurns color, PieceType type) => this.PiecePositionsFor(color).FirstOrDefault(pos => this[pos].Type == type);

		//private bool IsUnmovedKingAndRook(Position kingPos, Position rookPos)
		//{
		//	if (this.IsEmpty(kingPos) || this.IsEmpty(rookPos))
		//	{
		//		return false;
		//	}

		//	Piece king = this[kingPos];
		//	Piece rook = this[rookPos];

		//	return king.Type == PieceType.King && !king.HasMoved
		//		&& rook.Type == PieceType.Rook && !rook.HasMoved;
		//}

		private bool IsUnmovedKingAndRook(Position kingPos, Position rookPos) => (this.IsEmpty(kingPos) || this.IsEmpty(rookPos))
			? false
			: this[kingPos].Type == PieceType.King && !this[kingPos].HasMoved
				&& this[rookPos].Type == PieceType.Rook && !this[rookPos].HasMoved;		
	}
}
