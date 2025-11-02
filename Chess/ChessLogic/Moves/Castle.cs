namespace ChessLogic.Moves
{
	using Commons.Enums;

	public class Castle : Move
	{
		private readonly Direction kingMoveDir;
		private readonly Position rookFromPos;
		private readonly Position rookToPos;

		public Castle(Position fromPos, Position toPos) : base(MoveType.Castling, fromPos, toPos)
		{
		}

		public Castle(MoveType type, Position kingPos) : base(type, kingPos, type == MoveType.CastlingKingside
			? new Position(kingPos.Row, 6)
			: new Position(kingPos.Row, 2))
		{
			if (type == MoveType.CastlingKingside)
			{
				this.kingMoveDir = Direction.East;
				this.rookFromPos = new Position(kingPos.Row, 7);
				this.rookToPos = new Position(kingPos.Row, 5);
			}
			else if (type == MoveType.CastlingQueenside)
			{
				this.kingMoveDir = Direction.West;
				this.rookFromPos = new Position(kingPos.Row, 0);
				this.rookToPos = new Position(kingPos.Row, 3);
			}
		}

		public override bool Execute(Board board)
		{
			new NormalMove(this.FromPos, this.ToPos).Execute(board);
			new NormalMove(this.rookFromPos, this.rookToPos).Execute(board);

			return false;
		}

		public override bool IsLegal(Board board)
		{
			PlayersTurns player = board[this.FromPos]?.Color ?? throw new InvalidOperationException("No piece at FromPos");

			if (board.IsInCheck(player))
			{
				return false;
			}

			Board copyBoard = board.Copy();

			Position kingPos = this.FromPos;

			for (int i = 0; i < 2; i++)
			{
				new NormalMove(kingPos, kingPos + this.kingMoveDir).Execute(copyBoard);
				kingPos += this.kingMoveDir;

				if (copyBoard.IsInCheck(player))
				{
					return false;
				}
			}

			return true;
		}
	}
}
