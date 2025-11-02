namespace ChessLogic.Pieces
{
	using ChessLogic.Moves;
	using Commons.Enums;

	public abstract class Piece
	{
		private readonly PieceType type;
		private readonly PlayersTurns color;
		private bool hasMoved;

		public Piece(PieceType type, PlayersTurns color)
		{
			this.type = type;
			this.color = color;
			this.hasMoved = false;
		}

		public virtual PieceType Type => this.type;

		public virtual PlayersTurns Color => this.color;

		public bool HasMoved
		{
			get => hasMoved;
			set => hasMoved = value;
		}

		public abstract Piece Copy();

		public abstract IEnumerable<Move> GetMoves(Position from, Board board);

		protected IEnumerable<Position> MovePositionsInDir(Position from, Board board, Direction dir)
		{
			for (Position pos = from + dir; Board.IsInside(pos); pos += dir)
			{
				if (board.IsEmpty(pos))
				{
					yield return pos;
				}
				else
				{
					if (board[pos].Color != this.Color)
					{
						yield return pos;
					}
					
					yield break;
				}
			}
		}

		protected IEnumerable<Position> MovePositionsInDirs(Position from, Board board, IEnumerable<Direction> dirs) => dirs.SelectMany(dir => MovePositionsInDir(from, board, dir));

		public virtual bool CanCaptureOpponentKing(Position position, Board board) => this.GetMoves(position, board).Any(move =>
			{
				Piece? piece = board[move.ToPos];
				return piece != null && piece.Type == PieceType.King && piece.Color != this.Color;
			});
		
	}
}
