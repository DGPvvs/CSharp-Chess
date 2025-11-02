namespace ChessLogic.Pieces
{
	using ChessLogic.Moves;
	using Commons.Enums;
	using System.Collections.Generic;

	public class King : Piece
	{
		private static readonly IEnumerable<Direction> dirs = new Direction[]
		{
			Direction.North,
			Direction.East,
			Direction.South,
			Direction.West,
			Direction.NorthEast,
			Direction.NorthWest,
			Direction.SouthEast,
			Direction.SouthWest
		};

		public King(PlayersTurns color) : base(PieceType.King, color)
		{
		}
		public override Piece Copy() => new King(this.Color)
		{
			HasMoved = this.HasMoved
		};

		public override IEnumerable<Move> GetMoves(Position from, Board board)
		{
			foreach (Position to in this.MovePositions(from, board))
			{
				yield return new NormalMove(from, to);
			}

			if (this.CanCastleKingside(from, board))
			{
				yield return new Castle(MoveType.CastlingKingside, from);
			}

			if (this.CanCastleQueenside(from, board))
			{
				yield return new Castle(MoveType.CastlingQueenside, from);
			}
		}

		public override bool CanCaptureOpponentKing(Position position, Board board) => this.MovePositions(position, board).Any(to =>
			{
				Piece? piece = board[to];
				return piece != null && piece.Type == PieceType.King;
			});

		private IEnumerable<Position> MovePositions(Position from, Board board)
		{
			foreach (Direction dir in King.dirs)
			{
				Position to = from + dir;
				if (Board.IsInside(to) && (board.IsEmpty(to) || board[to].Color != this.Color))
				{
					yield return to;
				}
			}
		}

		private static bool IsUnmovedRook(Position pos, Board board)
		{
			if (board.IsEmpty(pos))
			{
				return false;
			}

			Piece piece = board[pos];

			return piece.Type == PieceType.Rook && !piece.HasMoved;
		}

		private static bool AllEmpty(IEnumerable<Position> positions, Board board) => positions.All(pos => board.IsEmpty(pos));

		private bool CanCastleKingside(Position kingPos, Board board)
		{
			if (this.HasMoved)
			{
				return false;
			}

			Position rookPos = new Position(kingPos.Row, 7);

			IEnumerable<Position> betweenPositions = new Position[]
			{
				new Position(kingPos.Row, 5),
				new Position(kingPos.Row, 6)
			};

			return King.IsUnmovedRook(rookPos, board)
				&& King.AllEmpty(betweenPositions, board);
		}

		private bool CanCastleQueenside(Position kingPos, Board board)
		{
			if (this.HasMoved)
			{
				return false;
			}

			Position rookPos = new Position(kingPos.Row, 0);

			IEnumerable<Position> betweenPositions = new Position[]
			{
				new Position(kingPos.Row, 1),
				new Position(kingPos.Row, 2),
				new Position(kingPos.Row, 3)
			};

			return King.IsUnmovedRook(rookPos, board)
				&& King.AllEmpty(betweenPositions, board);
		}
	}
}
