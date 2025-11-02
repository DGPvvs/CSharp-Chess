namespace ChessLogic.Moves
{
	using ChessLogic.Pieces;
	using Commons.Enums;

	public class NormalMove : Move
	{
		public NormalMove(Position fromPos, Position toPos) : base(MoveType.Normal, fromPos, toPos)
		{
		}

		public override bool Execute(Board board)
		{
			Piece piece = board[this.FromPos];
			bool isCapture = !board.IsEmpty(this.ToPos);

			board[this.ToPos] = piece;
			board[this.FromPos] = null;
			piece.HasMoved = true;

			return isCapture || piece.Type == PieceType.Pawn;
		}
	}
}
