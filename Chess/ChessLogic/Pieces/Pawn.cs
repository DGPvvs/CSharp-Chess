namespace ChessLogic.Pieces
{
	using ChessLogic.Moves;
	using Commons.Enums;
	using System.Collections.Generic;

	public class Pawn : Piece
	{
		private readonly Direction forward;

		public Pawn(PlayersTurns color) : base(PieceType.Pawn, color)
		{			
			this.forward = color == PlayersTurns.White ? Direction.North : Direction.South;
		}

		public override Piece Copy() => new Pawn(this.Color)
										{
											HasMoved = this.HasMoved
										};

		public override IEnumerable<Move> GetMoves(Position from, Board board) => this.ForwardMoves(from, board).Concat(this.DiagonalMoves(from, board));

		public override bool CanCaptureOpponentKing(Position position, Board board) => this.DiagonalMoves(position, board).Any(move =>
			{
				Piece? piece = board[move.ToPos];
				return piece != null && piece.Type == PieceType.King;
			});

		private static IEnumerable<Move> PromotionMoves(Position from, Position to)
		{
			yield return new PawnPromotion(from, to, PieceType.Queen);
			yield return new PawnPromotion(from, to, PieceType.Rook);
			yield return new PawnPromotion(from, to, PieceType.Bishop);
			yield return new PawnPromotion(from, to, PieceType.Knight);
		}

		private static bool CanMoveTo(Position pos, Board board) => Board.IsInside(pos) && board.IsEmpty(pos);

		private bool CanCapture(Position pos, Board board) //=> Board.IsInside(pos) && !board.IsEmpty(pos) && board[pos].Color != this.Color;
		{
			if (!Board.IsInside(pos) || board.IsEmpty(pos))
			{
				return false;
			}

			return board[pos].Color != this.Color;
		}

		private IEnumerable<Move> ForwardMoves(Position from, Board board)
		{
			Position oneMovePosition = from + this.forward;

			if (Pawn.CanMoveTo(oneMovePosition, board))
			{
				if (oneMovePosition.Row == 0 || oneMovePosition.Row == 7)
				{
					foreach (Move promotionMove in Pawn.PromotionMoves(from, oneMovePosition))
					{
						yield return promotionMove;
					}
				}
				else
				{
					yield return new NormalMove(from, oneMovePosition);
				}

				Position twoMovePosition = oneMovePosition + this.forward;

				if (!this.HasMoved && Pawn.CanMoveTo(twoMovePosition, board))
				{
					yield return new DoublePawn(from, twoMovePosition);
				}
			}
		}

		private IEnumerable<Move> DiagonalMoves(Position from, Board board)
		{
			foreach (Direction dir in new Direction[] { Direction.West, Direction.East })
			{
				Position to = from + this.forward + dir;

				if (to == board.GetPawnSkipPosition(this.Color.Opponent()))
				{
					yield return new EnPassant(from, to);
				}
				else if (this.CanCapture(to, board))
				{
					if (to.Row == 0 || to.Row == 7)
					{
						foreach (Move promotionMove in Pawn.PromotionMoves(from, to))
						{
							yield return promotionMove;
						}
					}
					else
					{
						yield return new NormalMove(from, to);
					}
				}				
			}
		}
	}
}
