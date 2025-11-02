namespace ChessLogic.Pieces
{
	using ChessLogic.Moves;
	using Commons.Enums;
	using System.Collections.Generic;

	public class Bishop : Piece
	{
		private static readonly IEnumerable<Direction> dirs = new Direction[]
		{
			Direction.NorthEast,
			Direction.NorthWest,
			Direction.SouthEast,
			Direction.SouthWest
		};

		public Bishop(PlayersTurns color) : base(PieceType.Bishop, color)
		{			
		}

		public override Piece Copy() => new Bishop(this.Color)
										{
											HasMoved = this.HasMoved
										};

		public override IEnumerable<Move> GetMoves(Position from, Board board) => this.MovePositionsInDirs(from, board, Bishop.dirs).Select(to => new NormalMove(from, to));
	}
}
