namespace ChessLogic.Moves
{
	using ChessLogic.Pieces;
	using Commons.Enums;

	public class PawnPromotion : Move
	{
		private readonly PieceType newType;

		public PawnPromotion(Position fromPos, Position toPos) : base(MoveType.PawnPromotion, fromPos, toPos)
		{
		}

		public PawnPromotion(Position fromPos, Position toPos, PieceType newType) : this(fromPos, toPos)
		{
			this.newType = newType;			
		}

		public override bool Execute(Board board)
		{
			board[this.ToPos] = this.CreatePromotionPiece(board[this.FromPos].Color);
			board[this.ToPos].HasMoved = true;
			board[this.FromPos] = null;

			return true;
		}

		private Piece CreatePromotionPiece(PlayersTurns player) => this.newType == PieceType.Queen 
			? new Queen(player)
			: this.newType == PieceType.Rook
			? new Rook(player)
			: this.newType == PieceType.Bishop
			? new Bishop(player)
			: this.newType == PieceType.Knight
			? new Knight(player)
			: new Queen(player);
	}
}
