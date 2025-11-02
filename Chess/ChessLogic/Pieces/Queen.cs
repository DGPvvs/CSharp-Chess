namespace ChessLogic.Pieces
{
	using ChessLogic.Moves;
	using Commons.Enums;

	public class Queen : Piece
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

		public Queen(PlayersTurns color) : base(PieceType.Queen, color)
		{			
		}
		public override Piece Copy() => new Queen(this.Color)
										{
											HasMoved = this.HasMoved
										};

		public override IEnumerable<Move> GetMoves(Position from, Board board) => this.MovePositionsInDirs(from, board, Queen.dirs).Select(to => new NormalMove(from, to));
	}
}
