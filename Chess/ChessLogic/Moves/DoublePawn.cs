namespace ChessLogic.Moves
{
	using Commons.Enums;

	public class DoublePawn : Move
	{
		private readonly Position skippedPos;

		public DoublePawn(Position fromPos, Position toPos) : base(MoveType.DoublePawn, fromPos, toPos)
		{
			this.skippedPos = new Position((this.FromPos.Row + this.ToPos.Row) / 2, this.FromPos.Column);
		}

		public override bool Execute(Board board)
		{
			PlayersTurns player = board[this.FromPos]?.Color ?? throw new InvalidOperationException("No piece at FromPos");
			board.SetPawnSkipPosition(player, this.skippedPos);

			new NormalMove(this.FromPos, this.ToPos).Execute(board);

			return true;
		}
	}
}
