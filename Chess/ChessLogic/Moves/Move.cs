namespace ChessLogic.Moves
{
	using Commons.Enums;

	public abstract class Move
	{
		protected readonly MoveType moveType;
		protected readonly Position fromPos;
		protected readonly Position toPos;

		protected Move(MoveType moveType, Position fromPos, Position toPos)
		{
			this.moveType = moveType;
			this.fromPos = fromPos;
			this.toPos = toPos;
		}

		public MoveType MoveType => this.moveType;

		public Position FromPos => this.fromPos;

		public Position ToPos => this.toPos;

		public abstract bool Execute(Board board);

		public virtual bool IsLegal(Board board)
		{
			PlayersTurns player = board[this.FromPos]?.Color ?? throw new InvalidOperationException("No piece at FromPos");
			Board copyBoard = board.Copy();

			this.Execute(copyBoard);

			return !copyBoard.IsInCheck(player);
		}
	}
}
