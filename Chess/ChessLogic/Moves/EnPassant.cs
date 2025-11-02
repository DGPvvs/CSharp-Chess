namespace ChessLogic.Moves
{
	using Commons.Enums;

	public class EnPassant : Move
	{
		private readonly Position capturePos;

		public EnPassant(Position fromPos, Position toPos) : base(MoveType.EnPassant, fromPos, toPos)
		{
			this.capturePos = new Position(this.FromPos.Row, this.ToPos.Column);
		}

		public override bool Execute(Board board)
		{
			new NormalMove(this.FromPos, this.ToPos).Execute(board);
			board[this.capturePos] = null;

			return true;
		}
	}
}
