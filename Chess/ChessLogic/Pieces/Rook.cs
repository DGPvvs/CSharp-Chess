namespace ChessLogic.Pieces
{
	using ChessLogic.Moves;
	using Commons.Enums;
	using System.Collections.Generic;

	public class Rook : Piece
	{
		private static readonly IEnumerable<Direction> dirs = new Direction[]
		{
			Direction.North,
			Direction.East,
			Direction.South,
			Direction.West
		};

		public Rook(PlayersTurns color) : base(PieceType.Rook, color)
		{			
		}
		public override Piece Copy() => new Rook(this.Color)
										{
											HasMoved = this.HasMoved
										};

		public override IEnumerable<Move> GetMoves(Position from, Board board) => this.MovePositionsInDirs(from, board, Rook.dirs).Select(to => new NormalMove(from, to));
	}
}
